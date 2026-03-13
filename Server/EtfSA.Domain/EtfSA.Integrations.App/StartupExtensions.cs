namespace EtfSA.Integrations.App;

using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo.Model.Processing;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models;
using EtfSA.Integrations.Models.Configuration;

/// <summary>
/// Extension methods for registering Integrations services with the DI container.
/// </summary>
public static class StartupExtensions
{
  /// <summary>
  /// Adds Integrations services to the service collection.
  /// </summary>
  /// <param name="services">The service collection.</param>
  /// <param name="configuration">The application configuration.</param>
  /// <returns>The service collection.</returns>
  public static IServiceCollection AddIntegrationsServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    services.AddScoped<DbContextProcessingOptions<IntegrationsDbContext>>();
    services.AddDbContext<IntegrationsDbContext>(options =>
      options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

    services.AddScoped<IIntegrationsCommandService, Services.IntegrationsCommandService>();
    services.AddScoped<IIntegrationsQueryService, Services.IntegrationsQueryService>();

    services.Configure<TauApiSettings>(configuration.GetSection("TauApi"));
    services.Configure<HyphenApiSettings>(configuration.GetSection("HyphenApi"));
    services.Configure<KycddApiSettings>(configuration.GetSection("KycddApi"));

    TauApiSettings tauSettings = configuration.GetSection("TauApi").Get<TauApiSettings>()
      ?? new TauApiSettings();

    services.AddHttpClient("TauApi", client =>
    {
      if (!string.IsNullOrEmpty(tauSettings.BaseUrl))
      {
        client.BaseAddress = new Uri(tauSettings.BaseUrl);
      }

      if (!string.IsNullOrEmpty(tauSettings.Username) && !string.IsNullOrEmpty(tauSettings.Password))
      {
        var credentials = Convert.ToBase64String(
          System.Text.Encoding.UTF8.GetBytes($"{tauSettings.Username}:{tauSettings.Password}"));
        client.DefaultRequestHeaders.Authorization =
          new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
      }
    });

    HyphenApiSettings hyphenSettings = configuration.GetSection("HyphenApi").Get<HyphenApiSettings>()
      ?? new HyphenApiSettings();

    services.AddHttpClient("HyphenApi", client =>
    {
      client.BaseAddress = new Uri(hyphenSettings.BaseUrl);
    });

    KycddApiSettings kycddSettings = configuration.GetSection("KycddApi").Get<KycddApiSettings>()
      ?? new KycddApiSettings();

    services.AddHttpClient("KycddApi", client =>
    {
      if (!string.IsNullOrEmpty(kycddSettings.BaseUrl))
      {
        client.BaseAddress = new Uri(kycddSettings.BaseUrl);
      }
    });

    services.AddScoped<ITauApiClient, Services.TauApiClient>();
    services.AddScoped<IHyphenClient, Services.HyphenClient>();
    services.AddScoped<IKycddClient, Services.KycddClient>();
    services.AddScoped<IKycddWebhookOrchestrationService, Services.KycddWebhookOrchestrationService>();

    return services;
  }
}

