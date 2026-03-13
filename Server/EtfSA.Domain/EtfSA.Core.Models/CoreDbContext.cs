namespace EtfSA.Core.Models;

using Microsoft.EntityFrameworkCore;
using Neo.Model;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using EtfSA.Core.Models.Models;

/// <summary>
/// Database context for Core bounded context (system settings).
/// </summary>
public class CoreDbContext(
  DbContextOptions<CoreDbContext> options,
  DbContextProcessingOptions<CoreDbContext> processingOptions,
  ITenantService tenantService)
  : DbContextBase<CoreDbContext>(options, processingOptions, tenantService)
{

  /// <summary>
  /// Gets or sets the SystemSettings DbSet.
  /// </summary>
  public DbSet<SystemSetting> SystemSettings { get; set; } = null!;

  /// <summary>
  /// Gets or sets the SystemSettingValues DbSet.
  /// </summary>
  public DbSet<SystemSettingValue> SystemSettingValues { get; set; } = null!;

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<SystemSetting>().ToTable("SystemSettings");
    modelBuilder.Entity<SystemSettingValue>().ToTable("SystemSettingValues");

    modelBuilder.Entity<SystemSetting>()
      .HasMany(s => s.SystemSettingValues)
      .WithOne(v => v.SystemSetting)
      .HasForeignKey(v => v.SystemSettingId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
