using Microsoft.EntityFrameworkCore;
using Project3.Model.Entity;

namespace Project3.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<UserPosition> UserPositions => Set<UserPosition>();
    // B2
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserPosition>()
            .HasKey(up => new { up.UserId, up.PositionId });

        modelBuilder.Entity<UserPosition>()
            .HasOne(up => up.User)
            .WithMany(u => u.UserPositions)
            .HasForeignKey(up => up.UserId);

        modelBuilder.Entity<UserPosition>()
            .HasOne(up => up.Position)
            .WithMany(p => p.UserPositions)
            .HasForeignKey(up => up.PositionId);
        // B4
        modelBuilder.Entity<User>()
            .HasOne(u => u.Department)
            .WithMany(d => d.Users)
            .HasForeignKey(u => u.DepartmentId);
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
