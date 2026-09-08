using DeviceManager.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Data;

/// <summary>
/// EF Core DbContext for Device Manager.
/// Definerer DbSets, relationer og constraints.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSets — én per entitet
    public DbSet<Itreg> Devices => Set<Itreg>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<ApiRequestLog> ApiRequestLogs => Set<ApiRequestLog>();
    public DbSet<Setting> Settings => Set<Setting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Itreg — hovedtabel
        modelBuilder.Entity<Itreg>(entity =>
        {
            entity.ToTable("itreg");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SerialNumber).HasDatabaseName("idx_serialnumber");
            entity.HasIndex(e => e.Hostname).HasDatabaseName("idx_hostname");
            entity.HasIndex(e => e.Auid).HasDatabaseName("idx_auid");
        });

        // Role — brugerroller
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // ApiKey — API-nøgler med hash
        modelBuilder.Entity<ApiKey>(entity =>
        {
            entity.ToTable("api_keys");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.KeyPrefix).HasDatabaseName("idx_key_prefix");
            entity.HasOne(e => e.Role)
                  .WithMany(r => r.ApiKeys)
                  .HasForeignKey(e => e.RoleId);
        });

        // ApiRequestLog — audit log
        modelBuilder.Entity<ApiRequestLog>(entity =>
        {
            entity.ToTable("api_request_log");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.ApiKey)
                  .WithMany(a => a.RequestLogs)
                  .HasForeignKey(e => e.ApiKeyId);
        });

        // Setting — konfiguration
        modelBuilder.Entity<Setting>(entity =>
        {
            entity.ToTable("settings");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Key).IsUnique();
        });
    }
}