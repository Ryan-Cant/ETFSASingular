namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.Integrations.App.Services;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Dtos.Hyphen;
using EtfSA.Integrations.Models.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Scheduled program that submits pending bank verifications to Hyphen
/// and queries previously submitted ones for results.
/// Corresponds to ServerProgramId = 5.
/// </summary>
public class HyphenScheduleProgram : Infrastructure.ScheduledProgramBase
{
  /// <summary>
  /// Initializes a new instance of the <see cref="HyphenScheduleProgram"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory.</param>
  /// <param name="logger">The logger.</param>
  public HyphenScheduleProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<HyphenScheduleProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 5;

  /// <inheritdoc/>
  protected override string ProgramName => "Hyphen Schedule Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 300_000; // 5 minutes

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    var dbContext = serviceProvider.GetRequiredService<EtfSA.Integrations.Models.IntegrationsDbContext>();
    var hyphenClient = serviceProvider.GetRequiredService<IHyphenClient>();

    await SubmitPendingVerificationsAsync(dbContext, hyphenClient, cancellationToken).ConfigureAwait(false);
    await QueryPendingResponsesAsync(dbContext, hyphenClient, cancellationToken).ConfigureAwait(false);
  }

  private async Task SubmitPendingVerificationsAsync(
    EtfSA.Integrations.Models.IntegrationsDbContext dbContext,
    IHyphenClient hyphenClient,
    CancellationToken cancellationToken)
  {
    var pending = await dbContext.HyphenVerifications
      .Where(verification => verification.RequestSentDateTime == null)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    int submitted = 0;

    foreach (var verification in pending)
    {
      try
      {
        var request = BuildRequest(verification);
        var result = await hyphenClient.SubmitVerificationAsync(request).ConfigureAwait(false);

        verification.HyphenReference = result.TransactionReference;
        verification.RequestSentDateTime = DateTime.UtcNow;
        submitted++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Hyphen submit failed for HyphenVerificationId={verification.HyphenVerificationId}: {ex.Message}").ConfigureAwait(false);
      }
    }

    if (submitted > 0)
    {
      await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
      await WriteLogAsync($"Submitted {submitted} Hyphen verification(s).").ConfigureAwait(false);
    }
  }

  private async Task QueryPendingResponsesAsync(
    EtfSA.Integrations.Models.IntegrationsDbContext dbContext,
    IHyphenClient hyphenClient,
    CancellationToken cancellationToken)
  {
    var awaiting = await dbContext.HyphenVerifications
      .Where(verification => verification.RequestSentDateTime != null && verification.ResponseDateTime == null && verification.HyphenReference != null)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    int received = 0;

    foreach (var verification in awaiting)
    {
      try
      {
        var result = await hyphenClient.QueryVerificationAsync(verification.HyphenReference!).ConfigureAwait(false);

        if (result == null)
        {
          continue;
        }

        MapResultToEntity(result, verification);
        verification.ResponseDateTime = DateTime.UtcNow;
        received++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Hyphen query failed for HyphenVerificationId={verification.HyphenVerificationId}: {ex.Message}").ConfigureAwait(false);
      }
    }

    if (received > 0)
    {
      await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
      await WriteLogAsync($"Received {received} Hyphen verification response(s).").ConfigureAwait(false);
    }
  }

  private static HyphenVerificationRequest BuildRequest(HyphenVerification verification)
  {
    return new HyphenVerificationRequest
    {
      AccountNumber = verification.AccountNumber ?? string.Empty,
      BranchCode = verification.BranchCode ?? string.Empty,
      IdNumber = verification.IdNo ?? string.Empty,
      Initials = verification.FirstName ?? string.Empty,
      LastName = verification.Surname ?? string.Empty,
      PhoneNumber = verification.CellphoneNo ?? string.Empty,
      EmailAddress = verification.EmailAddress ?? string.Empty,
      UserReference = verification.HyphenVerificationId.ToString(),
    };
  }

  private static void MapResultToEntity(HyphenVerificationResult result, HyphenVerification verification)
  {
    verification.AccountExists = result.AccountExists;
    verification.AccountIdMatch = result.AccountIdMatch;
    verification.InitialsMatch = result.InitialsMatch;
    verification.SurnameNameMatch = result.SurnameNameMatch;
    verification.AccountOpen = result.AccountOpen;
    verification.AccountAcceptsCredits = result.AccountAcceptsCredits;
    verification.AccountAcceptsDebits = result.AccountAcceptsDebits;
    verification.AccountOpenGreaterThreeMonths = result.AccountOpenGreaterThreeMonths;
    verification.IsCellphoneNoValid = result.PhoneValid;
    verification.IsEmailAddressValid = result.EmailValid;
    verification.ResultCode = result.MessageCode;
    verification.ResultMessage = result.MessageDescription;
  }
}
