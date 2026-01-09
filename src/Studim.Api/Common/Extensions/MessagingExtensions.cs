using Studim.Api.Common.Configurations;
using Studim.Api.Common.Messaging;
using Studim.Api.Infrastructure;

namespace Studim.Api.Common.Extensions;

public static class MessagingExtensions
{
    /// <summary>
    /// Binds RabbitMQ settings from configuration.
    /// </summary>
    public static void BindRabbitMqSettings(
        this IServiceCollection services,
        IConfiguration configuration)
        => services.Configure<RabbitMqOptions>(
            configuration.GetSection(RabbitMqOptions.SectionName));
    
    /// <summary>
    /// Adds a RabbitMQ event publisher.
    /// </summary>
    public static void AddRabbitMqPublisher(
        this IServiceCollection services,
        IConfiguration configuration)
        => services.AddSingleton<IEventPublisher, RabbitMqPublisher>();

    /// <summary>
    /// Adds a RabbitMQ consumer for the specified event type.
    /// </summary>
    public static void AddRabbitMqConsumer<TEvent, THandler>(
        this IServiceCollection services,
        IConfiguration configuration)
        where TEvent : IEvent
        where THandler : class, IEventHandler<TEvent>
    {
        services.AddScoped<IEventHandler<TEvent>, THandler>();
        services.AddHostedService<RabbitMqConsumer<TEvent>>();
    }
}
