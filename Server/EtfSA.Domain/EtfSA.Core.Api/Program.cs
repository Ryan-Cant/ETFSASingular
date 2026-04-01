namespace EtfSA.Core.Api;

using System;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Neo.Extensions.DependencyInjection;
using EtfSA.BackgroundServices;
using EtfSA.Core.Api.Services;
using EtfSA.Core.App;
using EtfSA.Core.Contracts.Services;
using EtfSA.Integrations.App;
using EtfSA.Investors.App;
using EtfSA.Maintenance.App;
using EtfSA.Notifications.App;
using EtfSA.Reporting.App;
using EtfSA.Security.App;
using EtfSA.Trades.App;

/// <summary>
/// Application entry point.
/// </summary>
public class Program
{
  public static async Task Main(string[] args)
  {
    var builder = WebApplication.CreateBuilder(args);

    ConfigureKeyVault(builder);
    ConfigureHost(builder);
    ConfigureServices(builder);

    var app = builder.Build();

    await SeedSystemSettingsAsync(app).ConfigureAwait(false);
    ConfigurePipeline(app);

    app.Run();
  }

  private static void ConfigureKeyVault(WebApplicationBuilder builder)
  {
    // Key Vault configuration — skipped in Development; activated by KeyVault:Uri in UAT/Prod
    // Set KeyVault__Uri as an App Service Application Setting to enable
    if (!builder.Environment.IsDevelopment())
    {
      var keyVaultUri = builder.Configuration["KeyVault:Uri"];
      if (!string.IsNullOrEmpty(keyVaultUri))
      {
        builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUri), new DefaultAzureCredential());
      }
    }
  }

  private static void ConfigureHost(WebApplicationBuilder builder)
  {
    // Disable strict DI validation — some Neo framework services are optional at runtime
    builder.Host.UseDefaultServiceProvider(options =>
    {
      options.ValidateOnBuild = false;
      options.ValidateScopes = false;
    });
  }

  private static void ConfigureServices(WebApplicationBuilder builder)
  {
    // CORS policy for React frontend
    builder.Services.AddCors(options =>
    {
      options.AddDefaultPolicy(policy =>
      {
        var allowedOrigins = builder.Configuration
          .GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        policy.WithOrigins(allowedOrigins)
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials();
      });
    });

    // MVC, Swagger, SignalR
    builder.Services.AddControllersWithViews()
      .AddApplicationPart(typeof(Neo.Reporting.Controllers.ReportingController).Assembly);
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(swaggerOptions =>
    {
      swaggerOptions.CustomSchemaIds(type => type.FullName);
    });
    builder.Services.AddSignalR();

    // Neo framework infrastructure services
    builder.Services.AddSingleton<LazyCache.IAppCache, LazyCache.CachingService>();
    builder.Services.AddNeoModelValidation(builder.Configuration);
    builder.Services.AddNeoModelUtilityServices();

    // Domain services
    builder.Services.AddCoreServices(builder.Configuration);
    builder.Services.AddMaintenanceServices(builder.Configuration);
    builder.Services.AddInvestorsServices(builder.Configuration);
    builder.Services.AddTradesServices(builder.Configuration);
    builder.Services.AddIntegrationsServices(builder.Configuration);
    builder.Services.AddNotificationsServices(builder.Configuration);
    builder.Services.AddReportingServices(builder.Environment, builder.Configuration);

    // BackgroundServicesDbContext and ServiceSchedule services
    // Note: These services remain in Core.Api due to a circular dependency
    // (BackgroundServices → Core.App → BackgroundServices).
    builder.Services.AddNeoDbContext<BackgroundServicesDbContext>(options =>
    {
      options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    });
    builder.Services.AddScoped<IServiceScheduleQueryService, ServiceScheduleQueryService>();
    builder.Services.AddScoped<IServiceScheduleCommandService, ServiceScheduleCommandService>();

    // Security and authentication
    builder.Services.AddSecurityServices(builder.Configuration);
    builder.Services.AddJwtAuthentication(builder.Configuration);
  }

  private static async Task SeedSystemSettingsAsync(WebApplication app)
  {
    // Seed system settings defaults (graceful — schema may not exist yet).
    try
    {
      using var scope = app.Services.CreateScope();
      var coreDb = scope.ServiceProvider.GetService<EtfSA.Core.Models.CoreDbContext>();
      if (coreDb != null)
      {
        var logger = scope.ServiceProvider.GetService<ILoggerFactory>()
          ?.CreateLogger("SystemSettingsSeeder");
        await EtfSA.Core.App.Services.SystemSettingsSeeder.SeedAsync(coreDb, logger).ConfigureAwait(false);
      }
    }
    catch (Exception ex)
    {
      var logger = app.Services.GetService<ILoggerFactory>()
        ?.CreateLogger("Startup");
      logger?.LogWarning(ex, "System settings seeder failed — database may need migrations applied.");
    }
  }

  private static void ConfigurePipeline(WebApplication app)
  {
    if (app.Environment.IsDevelopment())
    {
      app.UseSwagger();
      app.UseSwaggerUI();
    }

    // Global exception handler — converts domain exceptions to proper HTTP responses
    app.UseExceptionHandler(errorApp =>
    {
      errorApp.Run(async context =>
      {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var logger = context.RequestServices.GetService<ILoggerFactory>()?.CreateLogger("ExceptionHandler");

        if (exception is Neo.Model.Exceptions.InvalidDomainOperationException domainEx)
        {
          context.Response.StatusCode = StatusCodes.Status400BadRequest;
          context.Response.ContentType = "application/json";
          await context.Response.WriteAsJsonAsync(new { error = domainEx.Message }).ConfigureAwait(false);
        }
        else if (exception is UnauthorizedAccessException)
        {
          context.Response.StatusCode = StatusCodes.Status401Unauthorized;
          context.Response.ContentType = "application/json";
          await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" }).ConfigureAwait(false);
        }
        else
        {
          logger?.LogError(exception, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
          context.Response.StatusCode = StatusCodes.Status500InternalServerError;
          context.Response.ContentType = "application/json";
          var message = app.Environment.IsDevelopment() ? exception?.Message ?? "Internal server error" : "Internal server error";
          await context.Response.WriteAsJsonAsync(new { error = message }).ConfigureAwait(false);
        }
      });
    });

    app.UseCors();

    if (!app.Environment.IsDevelopment())
    {
      app.UseHttpsRedirection();
    }
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
  }
}
