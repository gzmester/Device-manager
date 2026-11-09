using DeviceManager.Core.Entities;

namespace DeviceManager.Api.Configuration;

/// <summary>
/// Extension methods for registrering af services i DI-containeren.
/// Demonstrerer Clean Architecture: alle interfaces registreres her,
/// så API-laget ikke kender konkrete implementeringer.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registrerer alle repositories (Infrastructure-implementeringer af Core-interfaces).
    /// </summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<Core.Interfaces.Repositories.IDeviceRepository, Infrastructure.Repositories.DeviceRepository>();
        services.AddScoped<Core.Interfaces.Repositories.IEmployeeRepository, Infrastructure.Repositories.EmployeeRepository>();
        services.AddScoped<Core.Interfaces.Repositories.ILookupRepository<Category>, Infrastructure.Repositories.LookupRepository<Category>>();
        services.AddScoped<Core.Interfaces.Repositories.ILookupRepository<DeviceOs>, Infrastructure.Repositories.LookupRepository<DeviceOs>>();
        services.AddScoped<Core.Interfaces.Repositories.ILookupRepository<Department>, Infrastructure.Repositories.LookupRepository<Department>>();
        services.AddScoped<Core.Interfaces.Repositories.ILookupRepository<ItDepartment>, Infrastructure.Repositories.LookupRepository<ItDepartment>>();
        services.AddScoped<Core.Interfaces.Repositories.ILookupRepository<Status>, Infrastructure.Repositories.LookupRepository<Status>>();
        services.AddScoped<Core.Interfaces.Repositories.IApiKeyRepository, Infrastructure.Repositories.ApiKeyRepository>();
        services.AddScoped<Core.Interfaces.Repositories.IUserRepository, Infrastructure.Repositories.UserRepository>();
        services.AddScoped<Core.Interfaces.Repositories.IRefreshTokenRepository, Infrastructure.Repositories.RefreshTokenRepository>();
        services.AddScoped<Core.Interfaces.Repositories.IApiRequestLogRepository, Infrastructure.Repositories.ApiRequestLogRepository>();
        services.AddScoped<Core.Interfaces.Repositories.IRoleRepository, Infrastructure.Repositories.RoleRepository>();
        services.AddScoped<Core.Interfaces.Repositories.ISettingRepository, Infrastructure.Repositories.SettingRepository>();
        services.AddScoped<Core.Interfaces.Repositories.IQrCodeRepository, Infrastructure.Repositories.QrCodeRepository>();

        return services;
    }

    /// <summary>
    /// Registrerer alle services (Infrastructure-implementeringer af Core-interfaces).
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<Core.Interfaces.Services.IDeviceService, Infrastructure.Services.DeviceService>();
        services.AddScoped<Core.Interfaces.Services.IEmployeeService, Infrastructure.Services.EmployeeService>();
        services.AddScoped<Core.Interfaces.Services.IApiKeyService, Infrastructure.Services.ApiKeyService>();
        services.AddScoped<Core.Interfaces.Services.ISettingService, Infrastructure.Services.SettingService>();
        services.AddScoped<Core.Interfaces.Services.IIntuneSyncService, Infrastructure.Services.IntuneSyncService>();
        services.AddScoped<Core.Interfaces.Services.IAzureSyncService, Infrastructure.Services.AzureSyncService>();
        services.AddScoped<Core.Interfaces.Services.IReportService, Infrastructure.Services.ReportService>();
        services.AddScoped<Core.Interfaces.Services.IQrCodeService, Infrastructure.Services.QrCodeService>();

        return services;
    }
}