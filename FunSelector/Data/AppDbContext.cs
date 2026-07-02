using Microsoft.EntityFrameworkCore;

namespace FunSelector.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Wheel> Wheels => Set<Wheel>();
    public DbSet<WheelItem> WheelItems => Set<WheelItem>();
    public DbSet<Setting> Settings => Set<Setting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wheel>(entity =>
        {
            entity.Property(w => w.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(w => w.Name).IsUnique();
            entity.HasMany(w => w.Items)
                .WithOne()
                .HasForeignKey(i => i.WheelId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WheelItem>(entity =>
        {
            entity.Property(i => i.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(i => new { i.WheelId, i.Name }).IsUnique();
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(s => s.Key);
            entity.Property(s => s.Key).HasMaxLength(50);
            entity.Property(s => s.Value).HasMaxLength(200).IsRequired();
        });
    }
}
