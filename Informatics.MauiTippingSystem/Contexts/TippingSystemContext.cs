using Informatics.MauiTippingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace Informatics.MauiTippingSystem.Contexts;

public class TippingSystemContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Reseller> Resellers { get; set; }
    public DbSet<Farm> Farms { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<OrderProduct> OrderProducts { get; set; }

    public TippingSystemContext(DbContextOptions<TippingSystemContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Explicitly specify the table name to match your database schema
    modelBuilder.Entity<OrderProduct>().ToTable("OrderProduct");

    // Configure the many-to-many relationship
    modelBuilder.Entity<OrderProduct>()
        .HasKey(op => new { op.OrderId, op.ProductId });

    modelBuilder.Entity<OrderProduct>()
        .HasOne(op => op.Order)
        .WithMany(o => o.OrderProducts)
        .HasForeignKey(op => op.OrderId);

    modelBuilder.Entity<OrderProduct>()
        .HasOne(op => op.Product)
        .WithMany(p => p.OrderProducts)
        .HasForeignKey(op => op.ProductId);

    // If you have other entities with potentially mismatching table names,
    // you can specify their table names in a similar fashion:
    // modelBuilder.Entity<AnotherEntity>().ToTable("ActualTableName");
}
}


