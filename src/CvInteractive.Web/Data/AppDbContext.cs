using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<LlmConfiguration> LlmConfigurations => Set<LlmConfiguration>();
    public DbSet<LlmUsageRecord> LlmUsageRecords => Set<LlmUsageRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.ToTable("admin_users");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.Username)
                .HasColumnName("username")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.PasswordHash)
                .HasColumnName("password_hash")
                .IsRequired();

            entity.Property(e => e.PasswordChangedAt)
                .HasColumnName("password_changed_at");

            entity.Property(e => e.LastLoginAt)
                .HasColumnName("last_login_at");

            entity.HasIndex(e => e.Username)
                .IsUnique();
        });

        modelBuilder.Entity<LlmConfiguration>(entity =>
        {
            entity.ToTable("llm_configurations");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.Endpoint)
                .HasColumnName("endpoint")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.Model)
                .HasColumnName("model")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.SystemPrompt)
                .HasColumnName("system_prompt")
                .IsRequired();

            entity.Property(e => e.DefaultTemperature)
                .HasColumnName("default_temperature");

            entity.Property(e => e.DefaultMaxTokens)
                .HasColumnName("default_max_tokens");

            entity.Property(e => e.TimeoutSeconds)
                .HasColumnName("timeout_seconds");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<LlmUsageRecord>(entity =>
        {
            entity.ToTable("llm_usage_records");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.Slug)
                .HasColumnName("slug")
                .HasMaxLength(100);

            entity.Property(e => e.Model)
                .HasColumnName("model")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.TokensIn)
                .HasColumnName("tokens_in");

            entity.Property(e => e.TokensOut)
                .HasColumnName("tokens_out");

            entity.Property(e => e.DurationMs)
                .HasColumnName("duration_ms");

            entity.Property(e => e.Success)
                .HasColumnName("success");

            entity.Property(e => e.ErrorMessage)
                .HasColumnName("error_message")
                .HasMaxLength(500);

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");

            entity.HasIndex(e => e.Slug);
            entity.HasIndex(e => e.CreatedAt);
        });
    }
}
