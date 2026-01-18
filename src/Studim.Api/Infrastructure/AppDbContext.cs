using Microsoft.EntityFrameworkCore;
using Studim.Api.Domain;

namespace Studim.Api.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; init; }
    public DbSet<Student> Students { get; init; }
    public DbSet<Invitation> Invitations { get; init; }
    public DbSet<Curator> Curators { get; init; }
    public DbSet<StudentStatusHistory> StudentStatusHistory { get; init; }
    public DbSet<DocumentType> DocumentTypes { get; init; }
    public DbSet<Document> Documents { get; init; }
    public DbSet<DocumentFile> DocumentFiles { get; init; }
    public DbSet<DocumentStateHistory> DocumentStateHistory { get; init; }
    public DbSet<Address> Addresses { get; init; }
    public DbSet<University> Universities { get; init; }
    public DbSet<Specialization> Specializations { get; init; }
    public DbSet<Enrollment> Enrollments { get; init; }
    public DbSet<EnrollmentStatusHistory> EnrollmentStatusHistory { get; init; }
    public DbSet<OutboxMessage> OutboxMessages { get; init; }
    public DbSet<Contact> Contacts { get; init; }
}