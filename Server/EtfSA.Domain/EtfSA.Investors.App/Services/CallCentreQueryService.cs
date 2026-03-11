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
      .Include(i => i.InvestorStatus)
      .Where(i =>
        (i.FirstNames + " " + i.Surname).Contains(term) ||
        (i.IDNumber != null && i.IDNumber.Contains(term)) ||
        (i.EmailAddress != null && i.EmailAddress.Contains(term)) ||
        (i.CellphoneNo != null && i.CellphoneNo.Contains(term)))
      .Take(50)
      .ToListAsync()
      .ConfigureAwait(false);

    return investors.Select(i => new InvestorSearchResultDto
    {
      InvestorId = i.InvestorId,
      FirstName = i.FirstNames,
      Surname = i.Surname,
      IDNo = i.IDNumber,
      EmailAddress = i.EmailAddress,
      CellNo = i.CellphoneNo,
      InvestorStatusId = i.InvestorStatusId,
      InvestorStatusName = i.InvestorStatus?.InvestorStatusName ?? string.Empty,
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<List<InvestorHistoryDto>> GetPendingInvestorChangesAsync()
  {
    var pending = await investorsDbContext.InvestorHistories
      .Include(h => h.Investor)
      .Include(h => h.ChangedByUser)
      .Where(h => h.ChangeStatus == ChangeStatusPending)
      .OrderByDescending(h => h.CreateDateTime)
      .ToListAsync()
      .ConfigureAwait(false);

    return pending.Select(h => new InvestorHistoryDto
    {
      InvestorHistoryId = h.InvestorHistoryId,
      InvestorId = h.InvestorId,
      InvestorName = h.Investor != null
        ? $"{h.Investor.FirstNames} {h.Investor.Surname}"
        : string.Empty,
      ChangedByName = h.ChangedByUser != null
        ? $"{h.ChangedByUser.FirstName} {h.ChangedByUser.LastName}"
        : string.Empty,
      CreateDateTime = h.CreateDateTime,
      ChangeStatus = h.ChangeStatus,
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<List<InvestorChangeDetailDto>> GetInvestorChangeDetailsAsync(int investorHistoryId)
  {
    var history = await investorsDbContext.InvestorHistories
      .FirstOrDefaultAsync(h => h.InvestorHistoryId == investorHistoryId)
      .ConfigureAwait(false);

    if (history == null || !history.InvestorId.HasValue)
    {
      return [];
    }

    var investor = await investorsDbContext.Investors
      .Include(i => i.Province)
      .FirstOrDefaultAsync(i => i.InvestorId == history.InvestorId.Value)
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
      .Include(d => d.Investor)
      .Include(d => d.DocumentType)
      .Where(d => d.DocumentType != null && !d.DocumentType.BankingDocumentInd)
      .OrderByDescending(d => d.ModifiedOn)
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
      .Include(d => d.InvestorBankDetail)
        .ThenInclude(bd => bd!.Investor)
      .Include(d => d.DocumentType)
      .Where(d => d.InvestorBankDetail != null
        && d.InvestorBankDetail.BankDetailAuthorisedDate == null)
      .OrderByDescending(d => d.ModifiedOn)
      .ToListAsync()
      .ConfigureAwait(false);

    return docs.Select(d => new BankingDocAuthorisationDto
    {
      InvestorBankDetailDocumentId = d.InvestorBankDetailDocumentId,
      InvestorBankDetailId = d.InvestorBankDetailId,
      InvestorId = d.InvestorBankDetail?.InvestorId ?? 0,
      InvestorName = d.InvestorBankDetail?.Investor != null
        ? $"{d.InvestorBankDetail.Investor.FirstNames} {d.InvestorBankDetail.Investor.Surname}"
        : string.Empty,
      BankName = string.Empty, // Bank name requires Maintenance context lookup.
      AccountNo = d.InvestorBankDetail?.AccountNo ?? string.Empty,
      DocumentTypeName = d.DocumentType?.DocumentTypeName ?? string.Empty,
      DocumentName = d.DocumentName,
      ModifiedBy = d.ModifiedBy,
      UploadedByName = string.Empty,
      ModifiedOn = d.ModifiedOn,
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
