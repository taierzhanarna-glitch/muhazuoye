using Microsoft.EntityFrameworkCore;
using 作业7.Models;

namespace 作业7.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<TestCase> TestCases => Set<TestCase>();
    public DbSet<BugRecord> BugRecords => Set<BugRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Student>().HasIndex(x => x.StudentNumber).IsUnique();
        modelBuilder.Entity<AppUser>()
            .HasOne(x => x.StudentProfile)
            .WithOne(x => x.User)
            .HasForeignKey<Student>(x => x.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}