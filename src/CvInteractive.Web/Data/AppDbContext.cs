using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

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
    }
}
