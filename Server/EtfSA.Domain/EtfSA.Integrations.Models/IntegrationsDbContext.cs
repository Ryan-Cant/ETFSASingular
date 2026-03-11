namespace EtfSA.Integrations.Models;

using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Integrations.Models.Models;

/// <summary>
/// Database context for Integrations bounded context.
/// </summary>
public class IntegrationsDbContext : BaseDbContext
{
  /// <summary>
  /// Initializes a new instance of the <see cref="IntegrationsDbContext"/> class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  /// <param name="currentUserService">The current user service.</param>
  public IntegrationsDbContext(
    DbContextOptions<IntegrationsDbContext> options,
    ICurrentUserService? currentUserService = null) : base(options, currentUserService)
  {
  }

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
