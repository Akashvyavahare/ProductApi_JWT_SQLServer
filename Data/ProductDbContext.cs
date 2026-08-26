using Microsoft.EntityFrameworkCore;
using ProductApi_JWT_SQLServer.Models;
namespace ProductApi_JWT_SQLServer.Data;
public class ProductDbContext(DbContextOptions<ProductDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>(e => { e.ToTable("Products"); e.HasKey(x=>x.Id); e.Property(x=>x.Name).HasMaxLength(150).IsRequired(); e.Property(x=>x.Description).HasMaxLength(500); e.Property(x=>x.Price).HasColumnType("decimal(18,2)"); e.Property(x=>x.CreatedAt).HasDefaultValueSql("GETUTCDATE()"); });
        b.Entity<User>(e => { e.ToTable("Users"); e.HasKey(x=>x.Id); e.HasIndex(x=>x.Username).IsUnique(); e.Property(x=>x.Username).HasMaxLength(100).IsRequired(); e.Property(x=>x.PasswordHash).IsRequired(); });
    }
}
