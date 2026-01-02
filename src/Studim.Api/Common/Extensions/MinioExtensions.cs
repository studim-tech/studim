using Minio;
using Studim.Api.Common.Configurations;
using Studim.Api.Common.Interfaces;
using Studim.Api.Infrastructure;

namespace Studim.Api.Common.Extensions;

public static class MinioExtensions
{
    public static void AddMinioStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<MinioOptions>(
            configuration.GetSection(MinioOptions.SectionName));

        var options = configuration
            .GetSection(MinioOptions.SectionName)
            .Get<MinioOptions>() ?? new MinioOptions();

        services.AddSingleton<IMinioClient>(_ =>
        {
            var client = new MinioClient()
                .WithEndpoint(options.Endpoint)
                .WithCredentials(options.AccessKey, options.SecretKey);

            if (options.UseSsl)
                client.WithSSL();

            return client.Build();
        });

        services.AddSingleton<IFileStorage, MinioFileStorage>();
    }
}
