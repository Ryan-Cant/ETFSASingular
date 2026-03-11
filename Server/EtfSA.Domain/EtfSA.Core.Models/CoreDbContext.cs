namespace EtfSA.Core.Models;

using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;

/// <summary>
/// Database context for Core bounded context (system settings).
/// </summary>
public class CoreDbContext : BaseDbContext
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CoreDbContext"/> class.
  /// </summary>
  public CoreDbContext(
    DbContextOptions<CoreDbContext> options,
    ICurrentUserService? currentUserService = null) : base(options, currentUserService)
  {
  }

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
