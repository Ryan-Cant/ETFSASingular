namespace EtfSA.Investors.Contracts.Services;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Investors.Contracts.Dtos.CallCentre;

/// <summary>
/// Query service for call centre operations.
/// </summary>
public interface ICallCentreQueryService
{
  /// <summary>
  /// Gets user comments for an investor, optionally filtered by date range.
  /// </summary>
  Task<List<UserCommentDto>> GetUserCommentsForInvestorAsync(int investorId, DateTime? startDate = null, DateTime? endDate = null);

  /// <summary>
  /// Searches investors by name, ID number, or email for call centre lookup.
  /// </summary>
  Task<List<InvestorSearchResultDto>> SearchInvestorsAsync(string searchTerm);

  /// <summary>
  /// Gets all pending investor change requests (InvestorHistory with ChangeStatus = 0).
  /// </summary>
  Task<List<InvestorHistoryDto>> GetPendingInvestorChangesAsync();

  /// <summary>
  /// Gets the field-by-field diff between an InvestorHistory snapshot and the live Investor record.
  /// </summary>
  Task<List<InvestorChangeDetailDto>> GetInvestorChangeDetailsAsync(int investorHistoryId);

  /// <summary>
  /// Gets documents pending authorisation (non-banking document types).
  /// Returns InvestorDocuments where the investor's corresponding FICA status is pending.
  /// </summary>
  Task<List<DocumentAuthorisationDto>> GetPendingDocumentAuthorisationsAsync();

  /// <summary>
  /// Gets banking documents pending authorisation.
  /// Returns InvestorBankDetailDocuments where BankDetailAuthorisedDate is null.
  /// </summary>
  Task<List<BankingDocAuthorisationDto>> GetPendingBankingAuthorisationsAsync();
}
