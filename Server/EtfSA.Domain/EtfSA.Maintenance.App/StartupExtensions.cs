namespace EtfSA.Maintenance.App;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo.Model.Processing;
using EtfSA.Maintenance.App.Services;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models;

/// <summary>
/// Extension methods for configuring Maintenance services at startup.
/// </summary>
public static class StartupExtensions
{
  /// <summary>
  /// Adds Maintenance services to the service collection.
  /// </summary>
  /// <param name="services">The service collection.</param>
  /// <param name="configuration">The configuration.</param>
  /// <returns>The service collection for chaining.</returns>
  public static IServiceCollection AddMaintenanceServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    // Register DbContext
    services.AddScoped<DbContextProcessingOptions<MaintenanceDbContext>>();
    services.AddDbContext<MaintenanceDbContext>((serviceProvider, options) =>
    {
      var connectionString = configuration.GetConnectionString("DefaultConnection");
      options.UseSqlServer(connectionString);
    });

    // Register services
    services.AddScoped<IMaintenanceCommandService, MaintenanceCommandService>();
    services.AddScoped<IMaintenanceQueryService, MaintenanceQueryService>();

    return services;
  }
}
