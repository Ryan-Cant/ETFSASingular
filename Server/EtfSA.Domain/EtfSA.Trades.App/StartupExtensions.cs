namespace EtfSA.Trades.App;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo.Model.Processing;
using EtfSA.Trades.App.Services;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models;

/// <summary>
/// Extension methods for registering Trades services.
/// </summary>
public static class StartupExtensions
{
  /// <summary>
  /// Adds Trades services to the service collection.
  /// </summary>
  /// <param name="services">The service collection.</param>
  /// <param name="configuration">The configuration.</param>
  /// <returns>The service collection.</returns>
  public static IServiceCollection AddTradesServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    // Register DbContext
    services.AddScoped<DbContextProcessingOptions<TradesDbContext>>();
    services.AddDbContext<TradesDbContext>(options =>
    {
      options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
    });

    // Register services
    services.AddScoped<ITradesCommandService, TradesCommandService>();
    services.AddScoped<ITradesQueryService, TradesQueryService>();
    services.AddScoped<ITradeOrchestrationService, TradeOrchestrationService>();
    services.AddScoped<IDebitOrderOrchestrationService, DebitOrderOrchestrationService>();

    return services;
  }
}
