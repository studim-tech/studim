using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Messaging;
using Studim.Api.Domain;

namespace Studim.Api.Infrastructure;

public sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    IEventPublisher eventPublisher,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(10);
    private const int BatchSize = 20;
    private const int MaxRetryCount = 3;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly Dictionary<string, Type> EventTypeRegistry = new()
    {
        [nameof(Common.Messaging.Events.EmailSendRequestedEvent)] = typeof(Common.Messaging.Events.EmailSendRequestedEvent)
    };

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("OutboxProcessor started");
        while (!stoppingToken.IsCancellationRequested)
        {
            var processedCount = await ProcessPendingMessagesAsync(stoppingToken);
            if (processedCount == 0)
            {
                await Task.Delay(PollingInterval, stoppingToken);
            }
        }
        
        logger.LogInformation("OutboxProcessor stopped");
    }

    private async Task<int> ProcessPendingMessagesAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var messages = await FetchPendingMessagesAsync(dbContext, ct);
            
            if (messages.Count == 0)
                return 0;

            await Parallel.ForEachAsync(
                messages,
                new ParallelOptions 
                { 
                    MaxDegreeOfParallelism = 5, 
                    CancellationToken = ct 
                },
                async (message, token) 
                    => await ProcessMessageAsync(message, token));

            await dbContext.SaveChangesAsync(ct);
            
            logger.LogDebug("Bulk saved {Count} outbox messages", messages.Count);

            return messages.Count;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Error occurred while processing outbox messages");
            return 0;
        }
    }

    private static async Task<List<OutboxMessage>> FetchPendingMessagesAsync(
        AppDbContext dbContext, 
        CancellationToken ct)
    {
        return await dbContext.OutboxMessages
            .Where(m => m.State == OutboxMessageState.InProcess && m.RetryCount < MaxRetryCount)
            .OrderBy(m => m.OccurredAt)
            .Take(BatchSize)
            .ToListAsync(ct);
    }

    private async Task ProcessMessageAsync(OutboxMessage message, CancellationToken ct)
    {
        using var logScope = logger.BeginScope(
            new Dictionary<string, object> { ["OutboxMessageId"] = message.Id });

        try
        {
            var @event = DeserializeEvent(message);
            if (@event is null)
            {
                message.MarkAsFailed($"Failed to deserialize event of type '{message.Type}'");
                return;
            }

            // await eventPublisher.PublishAsync(@event, ct);
            message.MarkAsProcessed();
            
            logger.LogDebug("Successfully processed outbox message");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Failed to process outbox message. Retry count: {RetryCount}", 
                message.RetryCount + 1);
            
            message.MarkAsFailed(ex.Message);
        }
    }

    private IEvent? DeserializeEvent(OutboxMessage message)
    {
        if (!EventTypeRegistry.TryGetValue(message.Type, out var eventType))
        {
            logger.LogWarning("Unknown event type: {EventType}. Register it in EventTypeRegistry", 
                message.Type);
            return null;
        }
        try
        {
            return JsonSerializer.Deserialize(message.Content, eventType, JsonOptions) as IEvent;
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Failed to deserialize event content for type {EventType}", 
                message.Type);
            return null;
        }
    }
}
