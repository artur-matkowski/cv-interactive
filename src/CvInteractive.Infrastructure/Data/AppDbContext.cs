using CvInteractive.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Demo> Demos => Set<Demo>();
    public DbSet<ProjectDocument> ProjectDocuments => Set<ProjectDocument>();
    public DbSet<DemoDocument> DemoDocuments => Set<DemoDocument>();
    public DbSet<Slug> Slugs => Set<Slug>();
    public DbSet<AdminConfig> AdminConfigs => Set<AdminConfig>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.ThumbnailPath).HasMaxLength(500);
        });

        modelBuilder.Entity<Demo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ProjectId).IsUnique();
            entity.Property(e => e.EntryHtmlPath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.AssetsBundlePath).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.Project)
                .WithOne(p => p.Demo)
                .HasForeignKey<Demo>(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProjectDocument>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Filename).IsRequired().HasMaxLength(500);
            entity.Property(e => e.DocType).HasMaxLength(50);
            entity.HasOne(e => e.Project)
                .WithMany(p => p.ProjectDocuments)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DemoDocument>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Filename).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.Project)
                .WithMany(p => p.DemoDocuments)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Slug>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SlugValue).IsUnique();
            entity.Property(e => e.SlugValue).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<AdminConfig>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Key).IsUnique();
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
        });
    }
}
