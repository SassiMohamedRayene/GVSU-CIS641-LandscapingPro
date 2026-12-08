using LandscapingPro.Entities;
using Microsoft.EntityFrameworkCore;

namespace LandscapingPro.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<ServiceRequest> Requests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Customer>().HasIndex(customer => customer.Email).IsUnique();
        builder.Entity<ServiceRequest>().Property(request => request.Status).HasConversion<string>();
    }
}
