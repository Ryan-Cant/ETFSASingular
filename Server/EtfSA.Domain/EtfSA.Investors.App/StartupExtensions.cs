namespace EtfSA.Investors.App;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo.Model.Processing;
using EtfSA.Investors.App.Services;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models;

/// <summary>
/// Extension methods for registering Investors services.
/// </summary>
public static class StartupExtensions
{
  /// <summary>
  /// Adds Investors services to the service collection.
  /// </summary>
  /// <param name="services">The service collection.</param>
  /// <param name="configuration">The configuration.</param>
  /// <returns>The service collection.</returns>
  public static IServiceCollection AddInvestorsServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    // Register DbContext
    services.AddScoped<DbContextProcessingOptions<InvestorsDbContext>>();
    services.AddDbContext<InvestorsDbContext>(options =>
    {
      options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
    });

    // Register services
    services.AddScoped<IInvestorCommandService, InvestorCommandService>();
    services.AddScoped<IInvestorQueryService, InvestorQueryService>();
    services.AddScoped<IFicaService, FicaService>();
    services.AddScoped<IPortfolioOrchestrationService, PortfolioOrchestrationService>();
    services.AddScoped<IInvestorUpdateOrchestrationService, InvestorUpdateOrchestrationService>();
    services.AddScoped<IOtpWorkflowService, OtpWorkflowService>();
    services.AddScoped<IIdValidationService, IdValidationService>();
    services.AddScoped<ICallCentreQueryService, CallCentreQueryService>();
    services.AddScoped<ICallCentreCommandService, CallCentreCommandService>();

    return services;
  }
}
