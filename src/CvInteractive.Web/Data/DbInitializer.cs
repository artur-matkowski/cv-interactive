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

        if (!await context.LlmConfigurations.AnyAsync())
        {
            logger.LogInformation("Seeding default LLM configuration...");

            var llmConfig = new LlmConfiguration
            {
                Id = 1,
                Endpoint = "https://api.groq.com/openai/v1",
                Model = "llama-3.3-70b-versatile",
                SystemPrompt = "You are a helpful assistant for CV-Interactive, a portfolio showcase application. Be concise, friendly, and helpful when discussing projects.",
                DefaultTemperature = 0.7,
                DefaultMaxTokens = 2048,
                TimeoutSeconds = 120,
                UpdatedAt = DateTime.UtcNow
            };

            context.LlmConfigurations.Add(llmConfig);
            await context.SaveChangesAsync();

            logger.LogInformation("Default LLM configuration created");
        }

        if (!await context.VisitorSlugs.AnyAsync())
        {
            logger.LogInformation("Seeding demo visitor slug...");

            var demoSlug = new VisitorSlug
            {
                Value = "test-slug",
                EntryLimit = 100,
                EntriesUsed = 0,
                IsActive = true,
                Label = "Demo/Testing",
                CreatedAt = DateTime.UtcNow
            };

            context.VisitorSlugs.Add(demoSlug);
            await context.SaveChangesAsync();

            logger.LogInformation("Demo visitor slug 'test-slug' created");
        }
    }
}
