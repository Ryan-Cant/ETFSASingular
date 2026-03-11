namespace EtfSA.Reporting.Models;

using Microsoft.EntityFrameworkCore;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using Neo.Reporting.Models;

/// <summary>
/// EF Core DbContext for the Neo Reporting framework.
/// Inherits from <see cref="ReportingDbContextBase{TDbContext, TUser}"/> which provides
/// ReportRequests, ReportOperations, ReportDataEntries, OneTimeTokens, and Users tables.
/// </summary>
public class ReportingDbContext(
  DbContextOptions<ReportingDbContext> options,
  DbContextProcessingOptions<ReportingDbContext> processingOptions,
  ITenantService tenantService)
  : ReportingDbContextBase<ReportingDbContext, ReportingUser>(options, processingOptions, tenantService)
{
  /// <inheritdoc />
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // ReportingUser maps to the existing Users table managed by SecurityDbContext.
    // Exclude it from migrations since the table already exists.
    modelBuilder.Entity<ReportingUser>(entity =>
    {
      entity.ToTable("Users", t => t.ExcludeFromMigrations());
    });
  }
}
