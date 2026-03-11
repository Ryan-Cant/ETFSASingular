namespace EtfSA.Reporting.App;

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Neo.Extensions.DependencyInjection;
using Neo.Identity;
using Neo.Model.Identity;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using Neo.Reporting;
using EtfSA.Reporting.App.Infrastructure;
using EtfSA.Reporting.App.Services;
using EtfSA.Reporting.Contracts.Services;
using EtfSA.Reporting.Models;

using NeoIAuthorisationService = Neo.AuthorisationServer.Client.IAuthorisationService;

/// <summary>
/// DI registration for reporting services.
/// </summary>
public static class StartupExtensions
{
  /// <summary>
  /// Registers Neo Reporting framework and EtfSA reporting services.
  /// </summary>
  public static IServiceCollection AddReportingServices(
    this IServiceCollection services,
    IHostEnvironment environment,
    IConfiguration configuration)
  {
    // EtfSA custom reporting services (distribution queries, statement pass-through, mandate PDF).
    services.AddScoped<IDistributionQueryService, DistributionQueryService>();
    services.AddScoped<IStatementService, StatementService>();
    services.AddScoped<IDebitOrderMandateService, DebitOrderMandateService>();
    services.AddScoped<Reports.DebitOrderMandate.DebitOrderMandateBuilder>();

    // Neo framework infrastructure required by ReportingDbContextBase.
    services.AddSingleton<ITenantService, SingleTenantService>();
    services.AddScoped<DbContextProcessingOptions<ReportingDbContext>>();

    // Register ReportingDbContext + as IUsersDbContext<ReportingUser>.
    services.AddDbContext<ReportingDbContext>(options =>
      options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
    services.AddScoped<IUsersDbContext<ReportingUser>>(sp => sp.GetRequiredService<ReportingDbContext>());

    // Neo identity/authorisation adapters.
    services.AddScoped<NeoIAuthorisationService, NeoAuthorisationServiceAdapter>();
    services.AddSingleton<IUserMapper<ReportingUser>, ReportingUserMapper>();

    // Neo Reporting framework registration (sync reports, DB cache, IronPdf + EPPlus Excel).
    // Pass Reporting.App assembly for report scanning (reports live here, not in Reporting.Models).
    services.AddReportingWithDbCache<ReportingDbContext, ReportingUser, IronPdfChromeRenderer, Neo.Model.Excel.EPPlus.EPPlusExcelLayoutExporter>(
      environment,
      configuration,
      typeof(StartupExtensions).Assembly);

    return services;
  }
}

