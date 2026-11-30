using Microsoft.EntityFrameworkCore;
using MyJira.Domain.Entities;

namespace MyJira.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
{
    public DbSet<IssueItem> Issues => Set<IssueItem>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<IssueComment> Comments => Set<IssueComment>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}
