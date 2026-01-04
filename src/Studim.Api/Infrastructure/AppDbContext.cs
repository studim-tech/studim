using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Domain.User> Users { get; init; }
    public DbSet<Domain.Student> Students { get; init; }
    public DbSet<Domain.Invitation> Invitations { get; init; }
    public DbSet<Domain.Curator> Curators { get; init; }
    public DbSet<Domain.StudentStatusHistory> StudentStatusHistory { get; init; }
    public DbSet<Domain.DocumentType> DocumentTypes { get; init; }
    public DbSet<Domain.DocumentRequirement> DocumentRequirements { get; init; }
    public DbSet<Domain.StudentDocument> StudentDocuments { get; init; }
    public DbSet<Domain.DocumentBlob> DocumentBlobs { get; init; }
    public DbSet<Domain.DocumentStateHistory> DocumentStateHistory { get; init; }
}