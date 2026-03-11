namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Stub for the check query schedule program.
/// Full implementation deferred — requires porting the Singular CheckQueries framework.
/// Corresponds to ServerProgramId = 9.
/// </summary>
// TODO: Implement when a C# equivalent of Singular.CheckQueries is available.
public class CheckQueryScheduleProgram : Infrastructure.ScheduledProgramBase
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CheckQueryScheduleProgram"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory.</param>
  /// <param name="logger">The logger.</param>
  public CheckQueryScheduleProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<CheckQueryScheduleProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 9;

  /// <inheritdoc/>
  protected override string ProgramName => "Check Query Schedule Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 3_600_000; // 1 hour

  /// <inheritdoc/>
  protected override Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    return WriteLogAsync("Check query program deferred — Singular CheckQueries framework not yet ported.");
  }
}
