namespace EtfSA.BackgroundServices.Infrastructure;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EtfSA.Core.Models.Models;

/// <summary>
/// Abstract base class for scheduled background service programs.
/// Provides DB-driven interval configuration, job tracking, and structured logging.
/// </summary>
public abstract class ScheduledProgramBase : BackgroundService
{
  private readonly IServiceScopeFactory serviceScopeFactory;
  private readonly ILogger logger;

  /// <summary>
  /// The interval in milliseconds to sleep when the program is inactive before rechecking.
  /// </summary>
  private const int InactiveSleepMs = 300000; // 5 minutes

  /// <summary>
  /// Maximum length for log messages stored in ServerProgramLogs.
  /// </summary>
  private const int MaxLogMessageLength = 2000;

  /// <summary>
  /// Initializes a new instance of the <see cref="ScheduledProgramBase"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory for creating scoped services.</param>
  /// <param name="logger">The logger.</param>
  protected ScheduledProgramBase(
    IServiceScopeFactory serviceScopeFactory,
    ILogger logger)
  {
    this.serviceScopeFactory = serviceScopeFactory;
    this.logger = logger;
  }

  /// <summary>
  /// Gets the server program ID that identifies this program in the database.
  /// </summary>
  protected abstract int ServerProgramId { get; }

  /// <summary>
  /// Gets the display name of this program.
  /// </summary>
  protected abstract string ProgramName { get; }

  /// <summary>
  /// Gets the default execution interval in milliseconds, used when no DB value is configured.
  /// </summary>
  protected virtual int DefaultIntervalMs => 60000;

  /// <summary>
  /// Executes the scheduled work for this program within a scoped service provider.
  /// </summary>
  /// <param name="serviceProvider">The scoped service provider for resolving dependencies.</param>
  /// <param name="cancellationToken">The cancellation token.</param>
  protected abstract Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken);

  /// <inheritdoc/>
  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    this.logger.LogInformation(
      "{ProgramName} (ID={ServerProgramId}) starting",
      this.ProgramName,
      this.ServerProgramId);

    while (!stoppingToken.IsCancellationRequested)
    {
      int intervalMs = this.DefaultIntervalMs;

      try
      {
        using var scope = this.serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BackgroundServicesDbContext>();

        var serverProgram = await dbContext.ServerPrograms
          .AsNoTracking()
          .FirstOrDefaultAsync(program => program.ServerProgramId == this.ServerProgramId, stoppingToken)
          .ConfigureAwait(false);

        if (serverProgram != null)
        {
          intervalMs = serverProgram.IntervalMs > 0 ? serverProgram.IntervalMs : this.DefaultIntervalMs;

          if (!serverProgram.ActiveInd)
          {
            this.logger.LogDebug(
              "{ProgramName} is inactive, sleeping {SleepMs}ms before rechecking",
              this.ProgramName,
              InactiveSleepMs);

            await Task.Delay(InactiveSleepMs, stoppingToken).ConfigureAwait(false);
            continue;
          }
        }

        await ExecuteScheduledWorkAsync(scope.ServiceProvider, stoppingToken).ConfigureAwait(false);
      }
      catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
      {
        // Graceful shutdown — exit the loop
        break;
      }
      catch (Exception ex)
      {
        this.logger.LogError(
          ex,
          "{ProgramName} encountered an error during execution",
          this.ProgramName);

        await WriteLogAsync($"Error: {ex.Message}").ConfigureAwait(false);
      }

      await Task.Delay(intervalMs, stoppingToken).ConfigureAwait(false);
    }

    this.logger.LogInformation(
      "{ProgramName} (ID={ServerProgramId}) stopped",
      this.ProgramName,
      this.ServerProgramId);
  }

  /// <summary>
  /// Writes a log entry to the ServerProgramLogs table.
  /// </summary>
  /// <param name="message">The log message.</param>
  protected async Task WriteLogAsync(string message)
  {
    try
    {
      using var scope = this.serviceScopeFactory.CreateScope();
      var dbContext = scope.ServiceProvider.GetRequiredService<BackgroundServicesDbContext>();

      var logEntry = new ServerProgramLog
      {
        ServerProgramId = this.ServerProgramId,
        LogMessage = message.Length > MaxLogMessageLength ? message[..MaxLogMessageLength] : message,
        LogDateTime = DateTime.UtcNow,
      };

      dbContext.ServerProgramLogs.Add(logEntry);
      await dbContext.SaveChangesAsync().ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      // Avoid infinite recursion — log to ILogger only
      this.logger.LogError(
        ex,
        "{ProgramName} failed to write log entry to database: {Message}",
        this.ProgramName,
        message);
    }
  }

  /// <summary>
  /// Gets the last run date for a named job within this program.
  /// </summary>
  /// <param name="serviceProvider">The scoped service provider.</param>
  /// <param name="jobName">The job name.</param>
  /// <returns>The last run date, or <see cref="DateTime.MinValue"/> if the job has never run.</returns>
  protected async Task<DateTime> GetLastRunDateAsync(IServiceProvider serviceProvider, string jobName)
  {
    var dbContext = serviceProvider.GetRequiredService<BackgroundServicesDbContext>();

    var job = await dbContext.ServerProgramJobs
      .AsNoTracking()
      .FirstOrDefaultAsync(programJob => programJob.ServerProgramId == this.ServerProgramId && programJob.JobName == jobName)
      .ConfigureAwait(false);

    return job?.LastRunDate ?? DateTime.MinValue;
  }

  /// <summary>
  /// Marks a named job as complete by updating its last run date.
  /// Creates the job record if it does not exist.
  /// </summary>
  /// <param name="serviceProvider">The scoped service provider.</param>
  /// <param name="jobName">The job name.</param>
  /// <param name="runDate">The date and time to record as the last run.</param>
  protected async Task MarkJobCompleteAsync(
    IServiceProvider serviceProvider,
    string jobName,
    DateTime runDate)
  {
    var dbContext = serviceProvider.GetRequiredService<BackgroundServicesDbContext>();

    var job = await dbContext.ServerProgramJobs
      .FirstOrDefaultAsync(programJob => programJob.ServerProgramId == this.ServerProgramId && programJob.JobName == jobName)
      .ConfigureAwait(false);

    if (job == null)
    {
      job = new ServerProgramJob
      {
        ServerProgramId = this.ServerProgramId,
        JobName = jobName,
        LastRunDate = runDate,
      };

      dbContext.ServerProgramJobs.Add(job);
    }
    else
    {
      job.LastRunDate = runDate;
    }

    await dbContext.SaveChangesAsync().ConfigureAwait(false);
  }
}
