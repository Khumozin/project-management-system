using Microsoft.EntityFrameworkCore;
using PMS.ProjectService.Domain;
using PMS.ProjectService.Domain.Common;

namespace PMS.ProjectService.Infrastructure;

public class ProjectServiceDbContext : DbContext
{
    public ProjectServiceDbContext(DbContextOptions<ProjectServiceDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(100);
        });
    }

    public virtual async Task<int> SaveChangesAsync()
    {
        foreach (var entry in ChangeTracker.Entries<BaseDomainEntity>())
        {
            entry.Entity.UpdatedAt = DateTime.Now;

            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.Now;
            }
        }

        return await base.SaveChangesAsync();
    }
}