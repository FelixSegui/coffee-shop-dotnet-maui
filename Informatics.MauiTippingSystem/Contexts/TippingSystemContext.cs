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

    public TippingSystemContext(DbContextOptions<TippingSystemContext> options) : base(options) { }

}















