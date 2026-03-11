namespace EtfSA.Notifications.Models;

using Microsoft.EntityFrameworkCore;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using Neo.NotificationServer;

/// <summary>
/// Database context for the Notifications bounded context.
/// Inherits all notification server tables from <see cref="NotificationsDbContextBase{TDbContext}"/>.
/// </summary>
public class EtfSANotificationsDbContext : NotificationsDbContextBase<EtfSANotificationsDbContext>
{
  /// <summary>
  /// Initializes a new instance of the <see cref="EtfSANotificationsDbContext"/> class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  /// <param name="processingOptions">The processing options.</param>
  /// <param name="tenantService">The tenant service.</param>
  public EtfSANotificationsDbContext(
    DbContextOptions<EtfSANotificationsDbContext> options,
    DbContextProcessingOptions<EtfSANotificationsDbContext> processingOptions,
    ITenantService tenantService)
    : base(options, processingOptions, tenantService)
  {
  }
}
