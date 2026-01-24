using CvInteractive.Web.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<AppDbContext>>();
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = serviceProvider.GetRequiredService<PasswordHasher<AdminUser>>();

        // Use EnsureCreated for in-memory database, Migrate for relational databases
        if (context.Database.IsRelational())
        {
            logger.LogInformation("Running database migrations...");
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations completed");
        }
        else
        {
            logger.LogInformation("Using in-memory database, creating schema...");
            await context.Database.EnsureCreatedAsync();
        }

        if (!await context.AdminUsers.AnyAsync())
        {
            logger.LogInformation("Seeding default admin user...");

            var adminUser = new AdminUser
            {
                Username = "admin"
            };
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "admin");

            context.AdminUsers.Add(adminUser);
            await context.SaveChangesAsync();

            logger.LogWarning("Default admin user created with password 'admin'. Please change this password immediately!");
        }
    }
}
