using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Domain.Student> Students { get; init; }
    public DbSet<Domain.Invitation> Invitations { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global query filter for soft delete (only Student uses soft delete)
        modelBuilder.Entity<Domain.Student>().HasQueryFilter(e => e.DeletedAt == null);
    }
}