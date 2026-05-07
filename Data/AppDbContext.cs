using Microsoft.EntityFrameworkCore;
using ProductReviewApi.Models;

namespace ProductReviewApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(p => p.CreatedAt)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Review>()
            .Property(r => r.CreatedAt)
            .ValueGeneratedOnAdd();
    }
}