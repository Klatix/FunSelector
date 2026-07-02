using Microsoft.EntityFrameworkCore;

namespace FunSelector.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<FoodItem> FoodItems => Set<FoodItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FoodItem>(entity =>
        {
            entity.Property(f => f.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(f => f.Name).IsUnique();
        });
    }
}
