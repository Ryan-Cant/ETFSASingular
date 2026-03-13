namespace EtfSA.Core.App;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using EtfSA.Core.App.Services;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models;
using EtfSA.Core.Models.Infrastructure;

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
    services.AddScoped<ICurrentUserService, CurrentUserService>();
    services.AddScoped<IAuthorisationService, AuthorisationService>();

    // Neo authorisation adapter required by Neo's RequireRoleAttribute.
    services.AddScoped<Neo.AuthorisationServer.Client.IAuthorisationService,
      Infrastructure.NeoAuthorisationServiceAdapter>();

    // Neo framework infrastructure required by all DbContextBase-derived contexts.
    services.AddSingleton<ITenantService, SingleTenantService>();

    if (configuration != null)
    {
      services.AddScoped<DbContextProcessingOptions<CoreDbContext>>();
      services.AddDbContext<CoreDbContext>(options =>
      {
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
      });
    }

    services.AddScoped<ISystemSettingsQueryService, SystemSettingsQueryService>();
    services.AddScoped<ISystemSettingsCommandService, SystemSettingsCommandService>();
    services.AddScoped<IDashboardQueryService, DashboardQueryService>();

    return services;
  }
}
