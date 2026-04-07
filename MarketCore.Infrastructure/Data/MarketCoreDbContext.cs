using MarketCore.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketCore.Infrastructure.Data;

public class MarketCoreDbContext : DbContext
{
    public MarketCoreDbContext(DbContextOptions<MarketCoreDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
        });
    }
}
