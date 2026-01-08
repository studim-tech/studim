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
        var options = new MinioOptions();
        configuration.GetSection(MinioOptions.SectionName).Bind(options);
        
        services.AddSingleton(options);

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
