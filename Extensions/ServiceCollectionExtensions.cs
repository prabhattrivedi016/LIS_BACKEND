using LisBackend.Data;
using LisBackend.Models.Common;
using LisBackend.Repositories;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services;
using LisBackend.Services.Interfaces;

namespace LisBackend.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers the database, cache, repositories and services. Add new modules here.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        // Redis cache
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Connection string 'Redis' is not configured.");
            options.InstanceName = configuration["Redis:InstanceName"] ?? "LIS:";
        });
        services.AddSingleton<ICacheService, RedisCacheService>();

        // Repositories
        services.AddScoped<ICenterMasterRepository, CenterMasterRepository>();
        services.AddScoped<IPickListMasterRepository, PickListMasterRepository>();
        services.AddScoped<IUserMasterRepository, UserMasterRepository>();
        services.AddScoped<IRateListMasterRepository, RateListMasterRepository>();
        services.AddScoped<IPaymentModeMasterRepository, PaymentModeMasterRepository>();
        services.AddScoped<ISequenceMasterRepository, SequenceMasterRepository>();
        services.AddScoped<ISalesMasterRepository, SalesMasterRepository>();
        services.AddScoped<IPanelMasterRepository, PanelMasterRepository>();
        services.AddScoped<ICenterSettingsMasterRepository, CenterSettingsMasterRepository>();
        services.AddScoped<IRoleMasterRepository, RoleMasterRepository>();
        services.AddScoped<IDoctorOptionRepository, DoctorOptionRepository>();
        services.AddScoped<IDoctorMasterRepository, DoctorMasterRepository>();
        services.AddScoped<IProMasterRepository, ProMasterRepository>();
        services.AddScoped<IReferDoctorMasterRepository, ReferDoctorMasterRepository>();
        services.AddScoped<IUserGroupMasterRepository, UserGroupMasterRepository>();
        services.AddScoped<IReferLabMasterRepository, ReferLabMasterRepository>();
        services.AddScoped<IDiscountApprovalMasterRepository, DiscountApprovalMasterRepository>();
        services.AddScoped<INavigationRepository, NavigationRepository>();
        services.AddScoped<IUserAuthorizationRepository, UserAuthorizationRepository>();
        services.AddScoped<ILabMasterRepository, LabMasterRepository>();
        services.AddScoped<ICenterConfigurationRepository, CenterConfigurationRepository>();
        services.AddScoped<IPrintSettingsRepository, PrintSettingsRepository>();
        services.AddScoped<IFieldBoyMasterRepository, FieldBoyMasterRepository>();
        services.AddScoped<ICollectionAreaMasterRepository, CollectionAreaMasterRepository>();
        services.AddScoped<IDepartmentMasterRepository, DepartmentMasterRepository>();

        // Services
        services.AddScoped<ICenterMasterService, CenterMasterService>();
        services.AddScoped<IPickListMasterService, PickListMasterService>();
        services.AddScoped<IUserMasterService, UserMasterService>();
        services.AddScoped<IRateListMasterService, RateListMasterService>();
        services.AddScoped<IPaymentModeMasterService, PaymentModeMasterService>();
        services.AddScoped<ISequenceMasterService, SequenceMasterService>();
        services.AddScoped<ISalesMasterService, SalesMasterService>();
        services.AddScoped<IPanelMasterService, PanelMasterService>();
        services.AddScoped<ICenterSettingsMasterService, CenterSettingsMasterService>();
        services.AddScoped<IRoleMasterService, RoleMasterService>();
        services.AddScoped<IDoctorOptionService, DoctorOptionService>();
        services.AddScoped<IDoctorMasterService, DoctorMasterService>();
        services.AddScoped<IProMasterService, ProMasterService>();
        services.AddScoped<IReferDoctorMasterService, ReferDoctorMasterService>();
        services.AddScoped<IUserGroupMasterService, UserGroupMasterService>();
        services.AddScoped<IReferLabMasterService, ReferLabMasterService>();
        services.AddScoped<IDiscountApprovalMasterService, DiscountApprovalMasterService>();
        services.AddScoped<INavigationService, NavigationService>();
        services.AddScoped<IUserAuthorizationService, UserAuthorizationService>();
        services.AddScoped<ILabMasterService, LabMasterService>();
        services.AddScoped<ICenterConfigurationService, CenterConfigurationService>();
        services.AddScoped<IPrintSettingsService, PrintSettingsService>();
        services.AddScoped<IEditorImageService, EditorImageService>();
        services.AddScoped<IFieldBoyMasterService, FieldBoyMasterService>();
        services.AddScoped<ICollectionAreaMasterService, CollectionAreaMasterService>();
        services.AddScoped<IDepartmentMasterService, DepartmentMasterService>();

        // Login (api/User): sessions, OTP over SMS, JWT tokens
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<LoginOtpSettings>(configuration.GetSection(LoginOtpSettings.SectionName));
        services.Configure<SmsSettings>(configuration.GetSection(SmsSettings.SectionName));
        services.AddScoped<ILoginRepository, LoginRepository>();
        // the logged-in user (from the JWT): createdBy / modifiedBy of every write
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ILoginService, LoginService>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddHttpClient<ISmsSender, SmsGuruSmsSender>(client => client.Timeout = TimeSpan.FromSeconds(15));

        return services;
    }
}
