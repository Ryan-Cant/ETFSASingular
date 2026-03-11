namespace EtfSA.Integrations.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models;
using EtfSA.Integrations.Models.Queries;

/// <summary>
/// Service implementation for Integrations query operations.
/// </summary>
/// <param name="integrationsDbContext">The integrations database context.</param>
public class IntegrationsQueryService(
  IntegrationsDbContext integrationsDbContext
) : IIntegrationsQueryService
{
  private readonly IntegrationsDbContext integrationsDbContext = integrationsDbContext;

  /// <inheritdoc/>
  public async Task<IReadOnlyList<HyphenVerificationLookup>> GetHyphenVerificationsAsync(
    HyphenVerificationCriteria criteria)
  {
    return await this.integrationsDbContext.HyphenVerifications
      .AsNoTracking()
      .Where(criteria.MatchesCriteria())
      .OrderByDescending(hyphenVerification => hyphenVerification.RequestSentDateTime)
      .Select(hyphenVerification => new HyphenVerificationLookup
      {
        HyphenVerificationId = hyphenVerification.HyphenVerificationId,
        InvestorBankDetailId = hyphenVerification.InvestorBankDetailId,
        Bank = hyphenVerification.Bank,
        BranchCode = hyphenVerification.BranchCode,
        AccountType = hyphenVerification.AccountType,
        AccountNumber = hyphenVerification.AccountNumber,
        BankAccountName = hyphenVerification.BankAccountName,
        FirstName = hyphenVerification.FirstName,
        Surname = hyphenVerification.Surname,
        IdNo = hyphenVerification.IdNo,
        RequestSentDateTime = hyphenVerification.RequestSentDateTime,
        HyphenReference = hyphenVerification.HyphenReference,
        ResponseDateTime = hyphenVerification.ResponseDateTime,
        AccountExists = hyphenVerification.AccountExists,
        AccountIdMatch = hyphenVerification.AccountIdMatch,
        InitialsMatch = hyphenVerification.InitialsMatch,
        SurnameNameMatch = hyphenVerification.SurnameNameMatch,
        AccountOpen = hyphenVerification.AccountOpen,
        AccountAcceptsCredits = hyphenVerification.AccountAcceptsCredits,
        AccountAcceptsDebits = hyphenVerification.AccountAcceptsDebits,
        AccountOpenGreaterThreeMonths = hyphenVerification.AccountOpenGreaterThreeMonths,
        ResultCode = hyphenVerification.ResultCode,
        ResultMessage = hyphenVerification.ResultMessage,
        IsCellphoneNoValid = hyphenVerification.IsCellphoneNoValid,
        IsEmailAddressValid = hyphenVerification.IsEmailAddressValid,
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<HyphenVerificationLookup>> GetHyphenVerificationsForBankDetailAsync(
    int investorBankDetailId)
  {
    return await this.integrationsDbContext.HyphenVerifications
      .AsNoTracking()
      .Where(hyphenVerification
        => hyphenVerification.InvestorBankDetailId == investorBankDetailId)
      .OrderByDescending(hyphenVerification => hyphenVerification.RequestSentDateTime)
      .Select(hyphenVerification => new HyphenVerificationLookup
      {
        HyphenVerificationId = hyphenVerification.HyphenVerificationId,
        InvestorBankDetailId = hyphenVerification.InvestorBankDetailId,
        Bank = hyphenVerification.Bank,
        BranchCode = hyphenVerification.BranchCode,
        AccountType = hyphenVerification.AccountType,
        AccountNumber = hyphenVerification.AccountNumber,
        BankAccountName = hyphenVerification.BankAccountName,
        FirstName = hyphenVerification.FirstName,
        Surname = hyphenVerification.Surname,
        IdNo = hyphenVerification.IdNo,
        RequestSentDateTime = hyphenVerification.RequestSentDateTime,
        HyphenReference = hyphenVerification.HyphenReference,
        ResponseDateTime = hyphenVerification.ResponseDateTime,
        AccountExists = hyphenVerification.AccountExists,
        AccountIdMatch = hyphenVerification.AccountIdMatch,
        InitialsMatch = hyphenVerification.InitialsMatch,
        SurnameNameMatch = hyphenVerification.SurnameNameMatch,
        AccountOpen = hyphenVerification.AccountOpen,
        AccountAcceptsCredits = hyphenVerification.AccountAcceptsCredits,
        AccountAcceptsDebits = hyphenVerification.AccountAcceptsDebits,
        AccountOpenGreaterThreeMonths = hyphenVerification.AccountOpenGreaterThreeMonths,
        ResultCode = hyphenVerification.ResultCode,
        ResultMessage = hyphenVerification.ResultMessage,
        IsCellphoneNoValid = hyphenVerification.IsCellphoneNoValid,
        IsEmailAddressValid = hyphenVerification.IsEmailAddressValid,
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public Task<PageResult<GlobalApiLogLookup>> GetGlobalApiLogsPagedAsync(PageRequest pageRequest)
  {
    return this.integrationsDbContext.GlobalApiLogs
      .AsNoTracking()
      .OrderByDescending(globalApiLog => globalApiLog.CreatedDateTime)
      .Select(globalApiLog => new GlobalApiLogLookup
      {
        GlobalApiLogId = globalApiLog.GlobalApiLogId,
        Address = globalApiLog.Address,
        InputJson = globalApiLog.InputJson,
        OutputJson = globalApiLog.OutputJson,
        CreatedBy = globalApiLog.CreatedBy,
        CreatedDateTime = globalApiLog.CreatedDateTime,
      })
      .ToPageAsync(pageRequest);
  }
}
