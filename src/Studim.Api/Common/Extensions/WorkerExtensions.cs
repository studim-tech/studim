using Studim.Api.Infrastructure;

namespace Studim.Api.Common.Extensions;

public static class WorkerExtensions
{
    public static void AddWorkers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHostedService<OutboxProcessor>();
    }
}