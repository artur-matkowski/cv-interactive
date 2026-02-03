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
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectDoc> ProjectDocs => Set<ProjectDoc>();
    public DbSet<VisitorSlug> VisitorSlugs => Set<VisitorSlug>();
    public DbSet<ProjectIndexEntry> ProjectIndexEntries => Set<ProjectIndexEntry>();
    public DbSet<SystemPrompt> SystemPrompts => Set<SystemPrompt>();
    public DbSet<ProjectFile> ProjectFiles => Set<ProjectFile>();
    public DbSet<ProviderApiKey> ProviderApiKeys => Set<ProviderApiKey>();
    public DbSet<CustomProvider> CustomProviders => Set<CustomProvider>();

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

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("projects");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Description)
                .HasColumnName("description")
                .HasMaxLength(2000);

            entity.Property(e => e.Type)
                .HasColumnName("type")
                .HasMaxLength(100);

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasConversion<int>();

            entity.Property(e => e.ThumbnailPath)
                .HasColumnName("thumbnail_path")
                .HasMaxLength(500);

            entity.Property(e => e.DemoPath)
                .HasColumnName("demo_path")
                .HasMaxLength(500);

            entity.Property(e => e.DemoVersion)
                .HasColumnName("demo_version");

            entity.Property(e => e.DemoSizeBytes)
                .HasColumnName("demo_size_bytes");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            entity.Property(e => e.PublishedAt)
                .HasColumnName("published_at");

            entity.HasIndex(e => e.Status);
        });

        modelBuilder.Entity<ProjectDoc>(entity =>
        {
            entity.ToTable("project_docs");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ProjectId)
                .HasColumnName("project_id");

            entity.Property(e => e.FileName)
                .HasColumnName("file_name")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.Title)
                .HasColumnName("title")
                .HasMaxLength(255);

            entity.Property(e => e.DocType)
                .HasColumnName("doc_type")
                .HasConversion<int>();

            entity.Property(e => e.SizeBytes)
                .HasColumnName("size_bytes");

            entity.Property(e => e.SortOrder)
                .HasColumnName("sort_order");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");

            entity.HasOne(e => e.Project)
                .WithMany(p => p.Documents)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.ProjectId, e.FileName })
                .IsUnique();
        });

        modelBuilder.Entity<VisitorSlug>(entity =>
        {
            entity.ToTable("visitor_slugs");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ProjectId)
                .HasColumnName("project_id");

            entity.Property(e => e.Value)
                .HasColumnName("value")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.EntryLimit)
                .HasColumnName("entry_limit");

            entity.Property(e => e.EntriesUsed)
                .HasColumnName("entries_used");

            entity.Property(e => e.IsActive)
                .HasColumnName("is_active");

            entity.Property(e => e.Label)
                .HasColumnName("label")
                .HasMaxLength(200);

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");

            entity.Property(e => e.ExpiresAt)
                .HasColumnName("expires_at");

            entity.HasOne(e => e.Project)
                .WithMany(p => p.VisitorSlugs)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.Value)
                .IsUnique();

            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.IsActive);
        });

        modelBuilder.Entity<ProjectIndexEntry>(entity =>
        {
            entity.ToTable("project_index_entries");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ProjectId)
                .HasColumnName("project_id");

            entity.Property(e => e.Summary)
                .HasColumnName("summary")
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(e => e.GeneratedAt)
                .HasColumnName("generated_at");

            entity.HasOne(e => e.Project)
                .WithOne(p => p.IndexEntry)
                .HasForeignKey<ProjectIndexEntry>(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.ProjectId)
                .IsUnique();
        });

        modelBuilder.Entity<SystemPrompt>(entity =>
        {
            entity.ToTable("system_prompts");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.PromptKey)
                .HasColumnName("prompt_key")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Content)
                .HasColumnName("content")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            entity.HasIndex(e => e.PromptKey)
                .IsUnique();
        });

        modelBuilder.Entity<ProjectFile>(entity =>
        {
            entity.ToTable("project_files");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ProjectId)
                .HasColumnName("project_id");

            entity.Property(e => e.RelativePath)
                .HasColumnName("relative_path")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.FileName)
                .HasColumnName("file_name")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.Extension)
                .HasColumnName("extension")
                .HasMaxLength(50);

            entity.Property(e => e.FileType)
                .HasColumnName("file_type")
                .HasConversion<int>();

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasConversion<int>();

            entity.Property(e => e.StatusReason)
                .HasColumnName("status_reason")
                .HasMaxLength(500);

            entity.Property(e => e.SizeBytes)
                .HasColumnName("size_bytes");

            entity.Property(e => e.UploadBatchId)
                .HasColumnName("upload_batch_id");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");

            entity.HasOne(e => e.Project)
                .WithMany(p => p.Files)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.ProjectId, e.RelativePath })
                .IsUnique();

            entity.HasIndex(e => new { e.ProjectId, e.FileType });
        });

        modelBuilder.Entity<ProviderApiKey>(entity =>
        {
            entity.ToTable("provider_api_keys");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ProviderId)
                .HasColumnName("provider_id")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.ApiKey)
                .HasColumnName("api_key")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            entity.Property(e => e.ModelsJson)
                .HasColumnName("models_json");

            entity.Property(e => e.ModelsFetchedAt)
                .HasColumnName("models_fetched_at");

            entity.HasIndex(e => e.ProviderId)
                .IsUnique();
        });

        modelBuilder.Entity<CustomProvider>(entity =>
        {
            entity.ToTable("custom_providers");

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.Identifier)
                .HasColumnName("identifier")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.DisplayName)
                .HasColumnName("display_name")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Endpoint)
                .HasColumnName("endpoint")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.RequiresApiKey)
                .HasColumnName("requires_api_key");

            entity.Property(e => e.ModelsJson)
                .HasColumnName("models_json");

            entity.Property(e => e.SortOrder)
                .HasColumnName("sort_order");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            entity.HasIndex(e => e.Identifier)
                .IsUnique();
        });
    }
}
