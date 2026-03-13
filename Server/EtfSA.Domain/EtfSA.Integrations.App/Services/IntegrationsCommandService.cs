namespace EtfSA.Integrations.App.Services;

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrackableEntities.Common.Core;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models;
using EtfSA.Integrations.Models.Models;
using EtfSA.Integrations.Models.Queries;

/// <summary>
/// Service implementation for Integrations command operations.
/// </summary>
/// <param name="integrationsDbContext">The integrations database context.</param>
public class IntegrationsCommandService(
  IntegrationsDbContext integrationsDbContext
) : IIntegrationsCommandService
{
  private readonly IntegrationsDbContext integrationsDbContext = integrationsDbContext;

  /// <inheritdoc/>
  public async Task<HyphenVerificationLookup?> SaveHyphenVerificationAsync(
    HyphenVerification hyphenVerification)
  {
    if (hyphenVerification.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteHyphenVerificationAsync(hyphenVerification.HyphenVerificationId)
        .ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateHyphenVerificationAsync(hyphenVerification)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteHyphenVerificationAsync(int hyphenVerificationId)
  {
    HyphenVerification hyphenVerification =
      await this.integrationsDbContext.HyphenVerifications
        .FirstOrDefaultAsync(hv => hv.HyphenVerificationId == hyphenVerificationId)
        .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"HyphenVerification with ID {hyphenVerificationId} not found.");

    this.integrationsDbContext.HyphenVerifications.Remove(hyphenVerification);
    await this.integrationsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task LogGlobalApiCallAsync(string address, string inputJson, string outputJson)
  {
    GlobalApiLog logEntry = new()
    {
      Address = address,
      InputJson = inputJson,
      OutputJson = outputJson,
      CreatedDateTime = DateTime.UtcNow,
    };

    this.integrationsDbContext.GlobalApiLogs.Add(logEntry);
    await this.integrationsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  private async Task<HyphenVerificationLookup> InsertOrUpdateHyphenVerificationAsync(
    HyphenVerification hyphenVerification)
  {
    this.integrationsDbContext.ApplyChanges(hyphenVerification);
    await this.integrationsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.integrationsDbContext.AcceptChanges(hyphenVerification);

    HyphenVerification saved = await this.integrationsDbContext.HyphenVerifications
      .AsNoTracking()
      .FirstAsync(hv => hv.HyphenVerificationId == hyphenVerification.HyphenVerificationId)
      .ConfigureAwait(false);

    return new HyphenVerificationLookup
    {
      HyphenVerificationId = saved.HyphenVerificationId,
      InvestorBankDetailId = saved.InvestorBankDetailId,
      Bank = saved.Bank,
      BranchCode = saved.BranchCode,
      AccountType = saved.AccountType,
      AccountNumber = saved.AccountNumber,
      BankAccountName = saved.BankAccountName,
      FirstName = saved.FirstName,
      Surname = saved.Surname,
      IdNo = saved.IdNo,
      RequestSentDateTime = saved.RequestSentDateTime,
      HyphenReference = saved.HyphenReference,
      ResponseDateTime = saved.ResponseDateTime,
      AccountExists = saved.AccountExists,
      AccountIdMatch = saved.AccountIdMatch,
      InitialsMatch = saved.InitialsMatch,
      SurnameNameMatch = saved.SurnameNameMatch,
      AccountOpen = saved.AccountOpen,
      AccountAcceptsCredits = saved.AccountAcceptsCredits,
      AccountAcceptsDebits = saved.AccountAcceptsDebits,
      AccountOpenGreaterThreeMonths = saved.AccountOpenGreaterThreeMonths,
      ResultCode = saved.ResultCode,
      ResultMessage = saved.ResultMessage,
      IsCellphoneNoValid = saved.IsCellphoneNoValid,
      IsEmailAddressValid = saved.IsEmailAddressValid,
    };
  }
}
