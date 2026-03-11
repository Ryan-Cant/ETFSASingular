namespace EtfSA.BackgroundServices;

using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;

/// <summary>
/// Database context for Background Services infrastructure tables.
/// </summary>
public class BackgroundServicesDbContext : BaseDbContext
{
  /// <summary>
  /// Initializes a new instance of the <see cref="BackgroundServicesDbContext"/> class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  /// <param name="currentUserService">The current user service.</param>
  public BackgroundServicesDbContext(
    DbContextOptions<BackgroundServicesDbContext> options,
    ICurrentUserService? currentUserService = null) : base(options, currentUserService)
  {
  }

  /// <summary>
  /// Gets or sets the ServerPrograms DbSet.
  /// </summary>
  public DbSet<ServerProgram> ServerPrograms { get; set; } = null!;

  /// <summary>
  /// Gets or sets the ServerProgramJobs DbSet.
  /// </summary>
  public DbSet<ServerProgramJob> ServerProgramJobs { get; set; } = null!;

  /// <summary>
  /// Gets or sets the ServerProgramLogs DbSet.
  /// </summary>
  public DbSet<ServerProgramLog> ServerProgramLogs { get; set; } = null!;

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Configure table names
    modelBuilder.Entity<ServerProgram>().ToTable("ServerPrograms");
    modelBuilder.Entity<ServerProgramJob>().ToTable("ServerProgramJobs");
    modelBuilder.Entity<ServerProgramLog>().ToTable("ServerProgramLogs");

    // Configure ServerProgram relationships
    modelBuilder.Entity<ServerProgram>()
      .HasMany(p => p.ServerProgramJobs)
      .WithOne(j => j.ServerProgram)
      .HasForeignKey(j => j.ServerProgramId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
