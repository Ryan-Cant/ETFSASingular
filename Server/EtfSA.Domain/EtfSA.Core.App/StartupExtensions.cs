namespace EtfSA.Core.App;

using EtfSA.Core.App.Services;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Security.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

    if (configuration != null)
    {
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
