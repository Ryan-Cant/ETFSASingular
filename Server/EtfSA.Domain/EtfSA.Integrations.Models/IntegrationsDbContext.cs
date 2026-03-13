namespace EtfSA.Integrations.Models;

using Microsoft.EntityFrameworkCore;
using Neo.Model;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using EtfSA.Integrations.Models.Models;

/// <summary>
/// Database context for Integrations bounded context.
/// </summary>
public class IntegrationsDbContext(
  DbContextOptions<IntegrationsDbContext> options,
  DbContextProcessingOptions<IntegrationsDbContext> processingOptions,
  ITenantService tenantService)
  : DbContextBase<IntegrationsDbContext>(options, processingOptions, tenantService)
{

  /// <summary>
  /// Gets or sets the HyphenVerifications DbSet.
  /// </summary>
  public DbSet<HyphenVerification> HyphenVerifications { get; set; } = null!;

  /// <summary>
  /// Gets or sets the GlobalApiLogs DbSet.
  /// </summary>
  public DbSet<GlobalApiLog> GlobalApiLogs { get; set; } = null!;

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Configure table names
    modelBuilder.Entity<HyphenVerification>().ToTable("HyphenVerifications");
    modelBuilder.Entity<GlobalApiLog>().ToTable("GlobalApiLogs");

    // Cross-context foreign keys are not enforced via EF relationships
  }
}
