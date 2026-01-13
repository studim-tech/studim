using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Common.Extensions;

public static class DatabaseExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    
    public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["Database:ConnectionString"] 
            ?? configuration.GetConnectionString("DefaultConnection");
        
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
    }

    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        var autoMigrate = app.Configuration.GetValue<bool>("Database:AutoMigrate");
        if (!autoMigrate)
            return;

        await using var scope = app.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        await dbContext.Database.MigrateAsync();
    }
    
    public static async Task ApplySeedDataAsync(this WebApplication app)
    {
        var autoSeed = app.Configuration.GetValue<bool>("Database:AutoSeed");
        if (!autoSeed)
            return;
        
        await using var scope = app.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
        
        var seedPath = Path.Combine(env.ContentRootPath, "Seed");
        
        await SeedUniversitiesAsync(dbContext, seedPath);
        await SeedSpecializationsAsync(dbContext, seedPath);
        await SeedDocumentTypesAsync(dbContext, seedPath);
    }
    
    private static async Task SeedUniversitiesAsync(AppDbContext dbContext, string seedPath)
    {
        if (await dbContext.Universities.AnyAsync())
            return;
        
        var filePath = Path.Combine(seedPath, "universities.json");
        if (!File.Exists(filePath))
            return;
        
        var json = await File.ReadAllTextAsync(filePath);
        var seedData = JsonSerializer.Deserialize<List<UniversitySeed>>(json, JsonOptions);
        
        if (seedData is null || seedData.Count == 0)
            return;
        
        var universities = seedData.Select(s => University.Create(s.Name));
        dbContext.Universities.AddRange(universities);
        await dbContext.SaveChangesAsync();
    }
    
    private static async Task SeedSpecializationsAsync(AppDbContext dbContext, string seedPath)
    {
        if (await dbContext.Specializations.AnyAsync())
            return;
        
        var filePath = Path.Combine(seedPath, "specializations.json");
        if (!File.Exists(filePath))
            return;
        
        var json = await File.ReadAllTextAsync(filePath);
        var seedData = JsonSerializer.Deserialize<List<SpecializationSeed>>(json, JsonOptions);
        
        if (seedData is null || seedData.Count == 0)
            return;
        
        var specializations = seedData.Select(s => Specialization.Create(s.UniversityId, s.Name));
        dbContext.Specializations.AddRange(specializations);
        await dbContext.SaveChangesAsync();
    }
    
    private static async Task SeedDocumentTypesAsync(AppDbContext dbContext, string seedPath)
    {
        if (await dbContext.DocumentTypes.AnyAsync())
            return;
        
        var filePath = Path.Combine(seedPath, "document_types.json");
        if (!File.Exists(filePath))
            return;
        
        var json = await File.ReadAllTextAsync(filePath);
        var seedData = JsonSerializer.Deserialize<List<DocumentTypeSeed>>(json, JsonOptions);
        
        if (seedData is null || seedData.Count == 0)
            return;
        
        var documentTypes = seedData.Select(s => DocumentType.Create(s.Name, s.Code, s.Stage, s.Description, s.DeadlineAt));
        dbContext.DocumentTypes.AddRange(documentTypes);
        await dbContext.SaveChangesAsync();
    }

    
    #region Seed DTOs
    
    private record UniversitySeed(long Id, string Name);
    private record SpecializationSeed(long Id, long UniversityId, string Name);
    private record DocumentTypeSeed(long Id, string Name, string Code, string Stage, DateOnly? DeadlineAt, string? Description);
    
    #endregion
}
