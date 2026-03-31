namespace EtfSA.Core.App;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo.Extensions.DependencyInjection;
using Neo.Identity;
using Neo.Model.Identity;
using Neo.Model.MultiTenancy;
using EtfSA.Core.App.Infrastructure;
using EtfSA.Core.App.Services;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;

/// <summary>
/// Extension methods for configuring services at startup.
/// </summary>
public static class StartupExtensions
{
  /// <summary>
  /// Adds core services to the service collection.
  /// </summary>
  public static IServiceCollection AddCoreServices(
    this IServiceCollection services,
    IConfiguration? configuration = null)
  {
    services.AddHttpContextAccessor();
    services.AddScoped<IAuthorisationService, AuthorisationService>();

    // Neo authorisation adapter required by Neo's RequireRoleAttribute.
    services.AddScoped<Neo.AuthorisationServer.Client.IAuthorisationService,
      Infrastructure.NeoAuthorisationServiceAdapter>();

    // Neo framework infrastructure required by all DbContextBase-derived contexts.
    services.AddSingleton<ITenantService, SingleTenantService>();

    if (configuration != null)
    {
      services.AddNeoDbContext<CoreDbContext>(options =>
      {
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
      });

      // Neo user resolver: maps JWT claims to CoreUser via IUserResolver<CoreUser>.
      services.AddScoped<IUsersDbContext<CoreUser>>(sp => sp.GetRequiredService<CoreDbContext>());
      services.AddNeoClientUserResolver<CoreUser, CoreUserMapper>();
    }

    services.AddScoped<ISystemSettingsQueryService, SystemSettingsQueryService>();
    services.AddScoped<ISystemSettingsCommandService, SystemSettingsCommandService>();
    services.AddScoped<IDashboardQueryService, DashboardQueryService>();

    return services;
  }
}
