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

            // Kolonnerne i databasen har tbl_-præfiks
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Hostname).HasColumnName("tbl_hostname");
            entity.Property(e => e.SerialNumber).HasColumnName("tbl_serialnumber");
            entity.Property(e => e.Imei).HasColumnName("tbl_imei");
            entity.Property(e => e.Category).HasColumnName("tbl_category");
            entity.Property(e => e.ModelName).HasColumnName("tbl_modelname");
            entity.Property(e => e.Os).HasColumnName("tbl_os");
            entity.Property(e => e.Auid).HasColumnName("tbl_auid");
            entity.Property(e => e.Name).HasColumnName("tbl_name");
            entity.Property(e => e.UserEmail).HasColumnName("tbl_useremail");
            entity.Property(e => e.Department).HasColumnName("tbl_department");
            entity.Property(e => e.UserActive).HasColumnName("tbl_useractive");
            entity.Property(e => e.DeviceActive).HasColumnName("tbl_deviceactive");
            entity.Property(e => e.Status).HasColumnName("tbl_status");
            entity.Property(e => e.Comment).HasColumnName("tbl_comment");
            entity.Property(e => e.ItDept).HasColumnName("tbl_itdept");
            entity.Property(e => e.Modifier).HasColumnName("tbl_modifier");
            entity.Property(e => e.UserLogon).HasColumnName("tbl_userlogon");
            entity.Property(e => e.DeviceLogon).HasColumnName("tbl_devicelogon");
            entity.Property(e => e.Registration).HasColumnName("tbl_registration");
            entity.Property(e => e.BssDate).HasColumnName("tbl_bssdate");
            entity.Property(e => e.Warranty).HasColumnName("tbl_warrenty");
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