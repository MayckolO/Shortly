using Microsoft.EntityFrameworkCore;
using Shortly.Domain.Entities;
using Shortly.Infrastructure.Persistence;

namespace Shortly.Infrastructure.Seed;

public class DbInitializer
{
    public static async Task Seed(AppDbContext context, ILogger<DbInitializer> log)
    {
        log.LogInformation("Applying migrations...");

        await context.Database.MigrateAsync();

        log.LogInformation("Seeding database...");

        if (!context.Users.Any())
        {
            var admin = new User("admin1@shortly.com", BCrypt.Net.BCrypt.HashPassword("12345678"));
            context.Users.Add(admin);
            await context.SaveChangesAsync();
            log.LogInformation("Default user seeded.");
        }
    }
}