using DeviceManager.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Data;

/// <summary>
/// EF Core DbContext for Device Manager — matcher devicemanager_rasmus-skemaet.
/// devices er hovedtabel (normaliseret med FK-lookups); itreg er legacy og mappes ikke.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSets — én per entitet
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceUser> DeviceUsers => Set<DeviceUser>();
    public DbSet<DeviceStatusLog> DeviceStatusLogs => Set<DeviceStatusLog>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<DeviceOs> DeviceOs => Set<DeviceOs>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<ItDepartment> ItDepartments => Set<ItDepartment>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<ApiRequestLog> ApiRequestLogs => Set<ApiRequestLog>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<QrCode> QrCodes => Set<QrCode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ═══════════════════════════════════════════════════════
        // QrCode — QR-koder til scanning (checkout-flow)
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<QrCode>(entity =>
        {
            entity.ToTable("qr_codes");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Code).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ItemName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                  .ValueGeneratedOnAddOrUpdate()
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Code).IsUnique().HasDatabaseName("uq_qr_code");
            entity.HasIndex(e => e.IsAvailable).HasDatabaseName("idx_qr_available");
        });

        // ═══════════════════════════════════════════════════════
        // Device — hovedtabel (normaliseret)
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<Device>(entity =>
        {
            entity.ToTable("devices");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Hostname).HasMaxLength(100).IsRequired();
            entity.Property(e => e.SerialNumber).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Imei).HasMaxLength(20);
            entity.Property(e => e.ModelName).HasMaxLength(200);
            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                  .ValueGeneratedOnAddOrUpdate()
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.SerialNumber).HasDatabaseName("idx_serialnumber");
            entity.HasIndex(e => e.Hostname).HasDatabaseName("idx_hostname");

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Devices)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Os)
                  .WithMany(o => o.Devices)
                  .HasForeignKey(e => e.OsId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ItDepartment)
                  .WithMany(d => d.Devices)
                  .HasForeignKey(e => e.ItDepartmentId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ═══════════════════════════════════════════════════════
        // DeviceUser — bruger-tildelinger pr. enhed
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<DeviceUser>(entity =>
        {
            entity.ToTable("device_users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Auid).HasMaxLength(50).IsRequired();
            entity.Property(e => e.AssignedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Device)
                  .WithMany(d => d.DeviceUsers)
                  .HasForeignKey(e => e.DeviceId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Department)
                  .WithMany(dep => dep.DeviceUsers)
                  .HasForeignKey(e => e.DepartmentId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ═══════════════════════════════════════════════════════
        // DeviceStatusLog — statushistorik pr. enhed
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<DeviceStatusLog>(entity =>
        {
            entity.ToTable("device_status_logs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Device)
                  .WithMany(d => d.DeviceStatusLogs)
                  .HasForeignKey(e => e.DeviceId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Status)
                  .WithMany(s => s.DeviceStatusLogs)
                  .HasForeignKey(e => e.StatusId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══════════════════════════════════════════════════════
        // Lookup-tabeller
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<DeviceOs>(entity =>
        {
            entity.ToTable("operating_systems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<ItDepartment>(entity =>
        {
            entity.ToTable("it_departments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.ToTable("statuses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // ═══════════════════════════════════════════════════════
        // Role — brugerroller
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // ═══════════════════════════════════════════════════════
        // ApiKey — API-nøgler med hash
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<ApiKey>(entity =>
        {
            entity.ToTable("api_keys");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.KeyPrefix).HasMaxLength(20).IsRequired();
            entity.Property(e => e.KeyHash).HasMaxLength(64).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasIndex(e => e.KeyPrefix).HasDatabaseName("idx_key_prefix");

            entity.HasOne(e => e.Role)
                  .WithMany(r => r.ApiKeys)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══════════════════════════════════════════════════════
        // ApiRequestLog — audit log
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<ApiRequestLog>(entity =>
        {
            entity.ToTable("api_request_log");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Method).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Path).HasMaxLength(500).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.RequestedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.ApiKey)
                  .WithMany(a => a.RequestLogs)
                  .HasForeignKey(e => e.ApiKeyId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ═══════════════════════════════════════════════════════
        // User — login-brugere (koblet til roles)
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                  .ValueGeneratedOnAddOrUpdate()
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(e => e.Role)
                  .WithMany()
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══════════════════════════════════════════════════════
        // RefreshToken — session-fornyelse (hash i DB)
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TokenHash).HasMaxLength(64).IsRequired();
            entity.Property(e => e.CreatedByIp).HasMaxLength(45);
            entity.Property(e => e.ReplacedByToken).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.TokenHash).IsUnique();
            entity.HasIndex(e => e.UserId).HasDatabaseName("idx_refresh_tokens_user");

            entity.HasOne(e => e.User)
                  .WithMany(u => u.RefreshTokens)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══════════════════════════════════════════════════════
        // Setting — konfiguration
        // ═══════════════════════════════════════════════════════
        modelBuilder.Entity<Setting>(entity =>
        {
            entity.ToTable("settings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Value).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.HasIndex(e => e.Key).IsUnique();
        });
    }
}