namespace EtfSA.Core.Models;

using Microsoft.EntityFrameworkCore;
using Neo.Identity;
using Neo.Model;
using Neo.Model.Identity;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using EtfSA.Core.Models.Models;

/// <summary>
/// Database context for Core bounded context (system settings).
/// Implements <see cref="IUsersDbContext{TUser}"/> for Neo's user resolver framework.
/// </summary>
public class CoreDbContext(
  DbContextOptions<CoreDbContext> options,
  DbContextProcessingOptions<CoreDbContext> processingOptions,
  ITenantService tenantService)
  : DbContextBase<CoreDbContext>(options, processingOptions, tenantService),
    IUsersDbContext<CoreUser>
{

  /// <summary>
  /// Gets or sets the SystemSettings DbSet.
  /// </summary>
  public DbSet<SystemSetting> SystemSettings { get; set; } = null!;

  /// <summary>
  /// Gets or sets the SystemSettingValues DbSet.
  /// </summary>
  public DbSet<SystemSettingValue> SystemSettingValues { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Users DbSet for Neo's user resolver framework.
  /// </summary>
  public DbSet<CoreUser> Users { get; set; } = null!;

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

    // CoreUser maps to the existing Users table managed by SecurityDbContext.
    // Exclude from migrations since the table already exists.
    modelBuilder.Entity<CoreUser>(entity =>
    {
      entity.ToTable("Users", t => t.ExcludeFromMigrations());
    });
  }
}
