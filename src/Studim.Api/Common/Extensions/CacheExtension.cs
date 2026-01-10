using Microsoft.Extensions.Caching.Hybrid;

namespace Studim.Api.Common.Extensions;

public class CacheKeys
{
    public const string UserById = "user:{0}";
    public const string StudentById = "student:{0}";
    public const string CuratorById = "curator:{0}";
    public const string InvitationById = "invitation:{0}";
    public const string DocumentById = "document:{0}";
    public const string AddressById = "address:{0}";
    public const string EnrollmentById = "enrollment:{0}";
    public const string UniversityById = "university:{0}";
}

public static class CacheExtension
{
    public static void AddCacheHeaders(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.AddHybridCache(options =>
        {
            options.MaximumPayloadBytes = 1024 * 1024 * 10;
            options.MaximumKeyLength = 512;

            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(30),
                LocalCacheExpiration = TimeSpan.FromMinutes(30)
            };
        });
    }   
}