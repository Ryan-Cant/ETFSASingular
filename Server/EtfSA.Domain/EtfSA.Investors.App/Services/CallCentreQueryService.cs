namespace EtfSA.Investors.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Contracts.Dtos.CallCentre;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Query service for call centre operations.
/// </summary>
public class CallCentreQueryService(
  InvestorsDbContext investorsDbContext) : ICallCentreQueryService
{
  private const int ChangeStatusPending = 0;

  /// <inheritdoc/>
  public async Task<List<UserCommentDto>> GetUserCommentsForInvestorAsync(
    int investorId, DateTime? startDate = null, DateTime? endDate = null)
  {
    var query = investorsDbContext.UserComments
      .Include(uc => uc.Investor)
      .Include(uc => uc.User)
      .Include(uc => uc.CallType)
      .Where(uc => uc.InvestorId == investorId);

    if (startDate.HasValue)
    {
      query = query.Where(uc => uc.CommentDate >= startDate.Value);
    }

    if (endDate.HasValue)
    {
      query = query.Where(uc => uc.CommentDate <= endDate.Value);
    }

    var comments = await query
      .OrderByDescending(uc => uc.CommentDate)
      .ToListAsync()
      .ConfigureAwait(false);

    return comments.Select(uc => new UserCommentDto
    {
      UserCommentId = uc.UserCommentId,
      InvestorId = uc.InvestorId,
      InvestorName = uc.Investor != null
        ? $"{uc.Investor.FirstNames} {uc.Investor.Surname}"
        : string.Empty,
      UserId = uc.UserId,
      OperatorName = uc.User != null
        ? $"{uc.User.FirstName} {uc.User.LastName}"
        : string.Empty,
      CallTypeId = uc.CallTypeId,
      CallTypeName = uc.CallType?.CallTypeName ?? string.Empty,
      Comment = uc.Comment,
      CommentDate = uc.CommentDate,
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<List<InvestorSearchResultDto>> SearchInvestorsAsync(string searchTerm)
  {
    if (string.IsNullOrWhiteSpace(searchTerm))
    {
      return [];
    }

    string term = searchTerm.Trim();

    var investors = await investorsDbContext.Investors
      .Include(investor => investor.InvestorStatus)
      .Where(investor =>
        (investor.FirstNames + " " + investor.Surname).Contains(term) ||
        (investor.IDNumber != null && investor.IDNumber.Contains(term)) ||
        (investor.EmailAddress != null && investor.EmailAddress.Contains(term)) ||
        (investor.CellphoneNo != null && investor.CellphoneNo.Contains(term)))
      .Take(50)
      .ToListAsync()
      .ConfigureAwait(false);

    return investors.Select(investor => new InvestorSearchResultDto
    {
      InvestorId = investor.InvestorId,
      FirstName = investor.FirstNames,
      Surname = investor.Surname,
      IDNo = investor.IDNumber,
      EmailAddress = investor.EmailAddress,
      CellNo = investor.CellphoneNo,
      InvestorStatusId = investor.InvestorStatusId,
      InvestorStatusName = investor.InvestorStatus?.InvestorStatusName ?? string.Empty,
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<List<InvestorHistoryDto>> GetPendingInvestorChangesAsync()
  {
    var pending = await investorsDbContext.InvestorHistories
      .Include(history => history.Investor)
      .Include(history => history.ChangedByUser)
      .Where(history => history.ChangeStatus == ChangeStatusPending)
      .OrderByDescending(history => history.CreateDateTime)
      .ToListAsync()
      .ConfigureAwait(false);

    return pending.Select(history => new InvestorHistoryDto
    {
      InvestorHistoryId = history.InvestorHistoryId,
      InvestorId = history.InvestorId,
      InvestorName = history.Investor != null
        ? $"{history.Investor.FirstNames} {history.Investor.Surname}"
        : string.Empty,
      ChangedByName = history.ChangedByUser != null
        ? $"{history.ChangedByUser.FirstName} {history.ChangedByUser.LastName}"
        : string.Empty,
      CreateDateTime = history.CreateDateTime,
      ChangeStatus = history.ChangeStatus,
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<List<InvestorChangeDetailDto>> GetInvestorChangeDetailsAsync(int investorHistoryId)
  {
    var history = await investorsDbContext.InvestorHistories
      .FirstOrDefaultAsync(investorHistory => investorHistory.InvestorHistoryId == investorHistoryId)
      .ConfigureAwait(false);

    if (history == null || !history.InvestorId.HasValue)
    {
      return [];
    }

    var investor = await investorsDbContext.Investors
      .Include(inv => inv.Province)
      .FirstOrDefaultAsync(inv => inv.InvestorId == history.InvestorId.Value)
      .ConfigureAwait(false);

    if (investor == null)
    {
      return [];
    }

    return BuildChangeDetails(investor, history);
  }

  /// <inheritdoc/>
  public async Task<List<DocumentAuthorisationDto>> GetPendingDocumentAuthorisationsAsync()
  {
    // Non-banking documents where the investor's corresponding FICA status is still null/pending.
    var docs = await investorsDbContext.InvestorDocuments
      .Include(document => document.Investor)
      .Include(document => document.DocumentType)
      .Where(document => document.DocumentType != null && !document.DocumentType.BankingDocumentInd)
      .OrderByDescending(document => document.ModifiedOn)
      .ToListAsync()
      .ConfigureAwait(false);

    // Filter to only documents whose investor still has a null FICA status for that doc type.
    var pending = new List<DocumentAuthorisationDto>();
    foreach (var doc in docs)
    {
      if (doc.Investor == null)
      {
        continue;
      }

      bool isFicaPending = doc.DocumentTypeId switch
      {
        (int)Core.Models.Enums.DocumentType.Identity => doc.Investor.FicaStatusIdIdentity == null,
        (int)Core.Models.Enums.DocumentType.ProofOfAddress => doc.Investor.FicaStatusIdAddress == null,
        (int)Core.Models.Enums.DocumentType.TaxDocument => doc.Investor.FicaStatusIdTaxNumber == null,
        _ => false,
      };

      if (!isFicaPending)
      {
        continue;
      }

      pending.Add(new DocumentAuthorisationDto
      {
        InvestorDocumentId = doc.InvestorDocumentId,
        InvestorId = doc.InvestorId,
        InvestorName = $"{doc.Investor.FirstNames} {doc.Investor.Surname}",
        DocumentTypeName = doc.DocumentType?.DocumentTypeName ?? string.Empty,
        DocumentName = doc.DocumentName,
        ModifiedBy = doc.ModifiedBy,
        UploadedByName = string.Empty, // Resolved by controller or caller if needed.
        ModifiedOn = doc.ModifiedOn,
      });
    }

    return pending;
  }

  /// <inheritdoc/>
  public async Task<List<BankingDocAuthorisationDto>> GetPendingBankingAuthorisationsAsync()
  {
    var docs = await investorsDbContext.InvestorBankDetailDocuments
      .Include(document => document.InvestorBankDetail)
        .ThenInclude(bankDetail => bankDetail!.Investor)
      .Include(document => document.DocumentType)
      .Where(document => document.InvestorBankDetail != null
        && document.InvestorBankDetail.BankDetailAuthorisedDate == null)
      .OrderByDescending(document => document.ModifiedOn)
      .ToListAsync()
      .ConfigureAwait(false);

    return docs.Select(document => new BankingDocAuthorisationDto
    {
      InvestorBankDetailDocumentId = document.InvestorBankDetailDocumentId,
      InvestorBankDetailId = document.InvestorBankDetailId,
      InvestorId = document.InvestorBankDetail?.InvestorId ?? 0,
      InvestorName = document.InvestorBankDetail?.Investor != null
        ? $"{document.InvestorBankDetail.Investor.FirstNames} {document.InvestorBankDetail.Investor.Surname}"
        : string.Empty,
      BankName = string.Empty, // Bank name requires Maintenance context lookup.
      AccountNo = document.InvestorBankDetail?.AccountNo ?? string.Empty,
      DocumentTypeName = document.DocumentType?.DocumentTypeName ?? string.Empty,
      DocumentName = document.DocumentName,
      ModifiedBy = document.ModifiedBy,
      UploadedByName = string.Empty,
      ModifiedOn = document.ModifiedOn,
    }).ToList();
  }

  /// <summary>
  /// Builds the field-by-field diff between the live investor and the history snapshot.
  /// </summary>
  private static List<InvestorChangeDetailDto> BuildChangeDetails(Investor investor, InvestorHistory history)
  {
    var details = new List<InvestorChangeDetailDto>();

    AddDetail(details, "First Name", investor.FirstNames, history.FirstName);
    AddDetail(details, "Surname", investor.Surname, history.Surname);
    AddDetail(details, "ID Number", investor.IDNumber, history.IDNo);
    AddDetail(details, "Title", string.Empty, history.Title);
    AddDetail(details, "Tax Number", string.Empty, history.TaxNumber);
    AddDetail(details, "Address Line 1", investor.AddressLine1, history.AddressLine1);
    AddDetail(details, "Address Line 2", investor.AddressLine2, history.AddressLine2);
    AddDetail(details, "City", investor.City, history.City);
    AddDetail(details, "Suburb", string.Empty, history.Suburb);
    AddDetail(details, "Postal Code", investor.PostalCode, history.PostalCode);
    AddDetail(details, "Email Address", investor.EmailAddress, history.EmailAddress);
    AddDetail(details, "Cell Number", investor.CellphoneNo, history.CellNo);

    return details;
  }

  private static void AddDetail(List<InvestorChangeDetailDto> details, string fieldName, string? oldValue, string? newValue)
  {
    bool changed = !string.Equals(oldValue ?? string.Empty, newValue ?? string.Empty, StringComparison.Ordinal);
    details.Add(new InvestorChangeDetailDto
    {
      FieldName = fieldName,
      OldValue = oldValue,
      NewValue = newValue,
      HasChanged = changed,
    });
  }
}
