namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Scheduled program that logs a heartbeat and purges old log entries.
/// Corresponds to ServerProgramId = 1.
/// </summary>
public class SystemProgram : Infrastructure.ScheduledProgramBase
{
  /// <summary>
  /// The number of days to retain server program logs.
  /// </summary>
  private const int LogRetentionDays = 30;

  /// <summary>
  /// Initializes a new instance of the <see cref="SystemProgram"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory.</param>
  /// <param name="logger">The logger.</param>
  public SystemProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<SystemProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 1;

  /// <inheritdoc/>
  protected override string ProgramName => "System Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 3_600_000; // 1 hour

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    await WriteLogAsync("System OK").ConfigureAwait(false);

    var dbContext = serviceProvider.GetRequiredService<BackgroundServicesDbContext>();
    var cutoff = DateTime.UtcNow.AddDays(-LogRetentionDays);

    var deleted = await dbContext.ServerProgramLogs
      .Where(log => log.LogDateTime < cutoff)
      .ExecuteDeleteAsync(cancellationToken)
      .ConfigureAwait(false);

    if (deleted > 0)
    {
      await WriteLogAsync($"Cleared {deleted} old log entries older than {LogRetentionDays} days.").ConfigureAwait(false);
    }
  }
}
