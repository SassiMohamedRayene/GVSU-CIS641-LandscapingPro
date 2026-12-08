using LandscapingPro.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LandscapingPro.Data;

public static class SeedData
{
    public static async Task Initialize(AppDbContext db, bool development)
    {
        await db.Database.MigrateAsync();
        if (!await db.Services.AnyAsync())
        {
            db.Services.AddRange(
                new Service { Name = "Lawn mowing", Description = "A fresh cut, neat edges, and a clean finish for your lawn.", StartingPrice = 45 },
                new Service { Name = "Garden maintenance", Description = "Seasonal pruning, weeding, and care for garden beds.", StartingPrice = 75 },
                new Service { Name = "Yard cleanup", Description = "Clear leaves, branches, and debris for a fresh start.", StartingPrice = 95 });
        }
        if (development && !await db.Customers.AnyAsync(c => c.IsAdmin))
        {
            var admin = new Customer { Email = "owner@landscaping.test", IsAdmin = true };
            admin.PasswordHash = new PasswordHasher<Customer>().HashPassword(admin, "GardenDemo!641");
            db.Customers.Add(admin);
        }
        await db.SaveChangesAsync();
    }
}
