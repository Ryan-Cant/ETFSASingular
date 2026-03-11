namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Neo.Sms;

/// <summary>
/// Validates SMS (Cellfind) configuration and reports health status.
/// In the new system, OTP SMS is sent inline via <see cref="ISmsSender"/>;
/// queued notifications are handled by the Neo Notification Server.
/// This program serves as a periodic health check.
/// Corresponds to ServerProgramId = 4.
/// </summary>
public class SmsScheduledProgram : Infrastructure.ScheduledProgramBase
{
  /// <summary>
  /// Initializes a new instance of the <see cref="SmsScheduledProgram"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory.</param>
  /// <param name="logger">The logger.</param>
  public SmsScheduledProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<SmsScheduledProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 4;

  /// <inheritdoc/>
  protected override string ProgramName => "SMS Scheduled Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 120_000; // 2 minutes

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    var smsSender = serviceProvider.GetService<ISmsSender>();
    if (smsSender == null)
    {
      await WriteLogAsync("ISmsSender not registered. SMS delivery is unavailable.").ConfigureAwait(false);
      return;
    }

    await WriteLogAsync("SMS (Cellfind) sender is configured. OTP delivery handled inline.").ConfigureAwait(false);
  }
}
