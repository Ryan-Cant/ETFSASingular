namespace EtfSA.Notifications.App;

using System;
using EtfSA.Notifications.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo.Extensions;
using Neo.Extensions.DependencyInjection;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using Neo.NotificationServer.Options;

/// <summary>
/// Extension methods for registering Notifications services.
/// </summary>
public static class NotificationsStartupExtensions
{
    /// <summary>
    /// Adds Neo Notification Server services inline into the host application.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddNotificationsServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Single-tenant: always use tenant ID 0.
        services.AddSingleton<ITenantService>(new CustomTenantService { CurrentTenantId = 0 });
        services.AddScoped<IDbContextProcessor, TenantDbContextProcessor>();

        // Register the notifications DbContext using Neo's wrapper (registers DbContextProcessingOptions too).
        var defaultConnection = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection connection string is not configured.");

        services.AddNeoDbContext<EtfSANotificationsDbContext>(options =>
            options.UseSqlServer(defaultConnection));

        // Templating: Scriban engine.
        services.AddNeoTemplatisationServer<EtfSANotificationsDbContext>(configuration, opts =>
            opts.WithScribanTemplatingEngine());

        // Notifications: suppress Azure Service Bus message processor (not used in EtfSA).
        services.AddNeoNotificationServer<EtfSANotificationsDbContext>(configuration, opts =>
            opts.SuppressMessageProcessor());

        // Email sender: SendGrid via Neo.Email.SendGrid.
        services.AddNeoSendGridEmailSender(configuration.GetSection("NotificationSettings"));

        // SMS sender: Cellfind via Neo.Sms.Cellfind.
        services.AddNeoCellFindSmsSender(configuration);

        return services;
    }
}
