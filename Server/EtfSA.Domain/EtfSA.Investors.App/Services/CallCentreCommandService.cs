namespace EtfSA.Investors.App.Services;

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Neo.Identity;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Models;
using EtfSA.Investors.Contracts.Dtos.CallCentre;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Command service for call centre operations.
/// Implements dual-control authorisation patterns matching the VB call centre.
/// </summary>
public class CallCentreCommandService(
  InvestorsDbContext investorsDbContext,
  IUserResolver<CoreUser> userResolver) : ICallCentreCommandService
{
  private readonly InvestorsDbContext investorsDbContext = investorsDbContext;
  private readonly IUserResolver<CoreUser> userResolver = userResolver;

  /// <summary>Investor history change status: awaiting authorisation.</summary>
  private const int ChangeStatusPending = 0;

  /// <summary>Investor history change status: authorised by second user.</summary>
  private const int ChangeStatusAuthorised = 1;

  /// <summary>Investor history change status: rejected by second user.</summary>
  private const int ChangeStatusRejected = 2;

  /// <summary>FICA document verification status: verified.</summary>
  private const int FicaStatusVerified = 2;

  /// <inheritdoc/>
  public async Task<UserCommentDto> SaveUserCommentAsync(SaveUserCommentRequest request)
  {
    int currentUserId = userResolver.GetRequiredClaimUser().UserId;
    UserComment comment;

    if (request.UserCommentId.HasValue && request.UserCommentId.Value > 0)
    {
      comment = await investorsDbContext.UserComments
        .FirstOrDefaultAsync(uc => uc.UserCommentId == request.UserCommentId.Value)
        .ConfigureAwait(false)
        ?? throw new InvalidDomainOperationException("User comment not found.");

      comment.CallTypeId = request.CallTypeId;
      comment.Comment = request.Comment;
    }
    else
    {
      comment = new UserComment
      {
        InvestorId = request.InvestorId,
        UserId = currentUserId,
        CallTypeId = request.CallTypeId,
        Comment = request.Comment,
        CommentDate = DateTime.UtcNow,
      };
      investorsDbContext.UserComments.Add(comment);
    }

    await investorsDbContext.SaveChangesAsync().ConfigureAwait(false);

    // Reload with nav props for the response.
    await investorsDbContext.Entry(comment).Reference(uc => uc.Investor).LoadAsync().ConfigureAwait(false);
    await investorsDbContext.Entry(comment).Reference(uc => uc.User).LoadAsync().ConfigureAwait(false);
    await investorsDbContext.Entry(comment).Reference(uc => uc.CallType).LoadAsync().ConfigureAwait(false);

    return new UserCommentDto
    {
      UserCommentId = comment.UserCommentId,
      InvestorId = comment.InvestorId,
      InvestorName = comment.Investor != null
        ? $"{comment.Investor.FirstNames} {comment.Investor.Surname}"
        : string.Empty,
      UserId = comment.UserId,
      OperatorName = comment.User != null
        ? $"{comment.User.FirstName} {comment.User.LastName}"
        : string.Empty,
      CallTypeId = comment.CallTypeId,
      CallTypeName = comment.CallType?.CallTypeName ?? string.Empty,
      Comment = comment.Comment,
      CommentDate = comment.CommentDate,
    };
  }

  /// <inheritdoc/>
  public async Task DeleteUserCommentAsync(int userCommentId)
  {
    var comment = await investorsDbContext.UserComments
      .FirstOrDefaultAsync(uc => uc.UserCommentId == userCommentId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("User comment not found.");

    investorsDbContext.UserComments.Remove(comment);
    await investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task AuthoriseInvestorChangeAsync(AuthoriseRejectRequest request)
  {
    int currentUserId = userResolver.GetRequiredClaimUser().UserId;

    var history = await investorsDbContext.InvestorHistories
      .FirstOrDefaultAsync(investorHistory => investorHistory.InvestorHistoryId == request.Id)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor change request not found.");

    if (history.ChangeStatus != ChangeStatusPending)
    {
      throw new InvalidDomainOperationException("This change has already been processed.");
    }

    // Dual-control: different user must authorise.
    if (history.UserIDChanged == currentUserId)
    {
      throw new InvalidDomainOperationException(
        "Changes cannot be authorised by the same user that created the change.");
    }

    history.UserIDAuthorised = currentUserId;
    history.AuthDateTime = DateTime.UtcNow;
    history.ChangeStatus = request.Approved ? ChangeStatusAuthorised : ChangeStatusRejected;

    if (request.Approved && history.InvestorId.HasValue)
    {
      await ApplyHistoryToInvestorAsync(history).ConfigureAwait(false);
    }

    await investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task AuthoriseDocumentAsync(AuthoriseRejectRequest request)
  {
    int currentUserId = userResolver.GetRequiredClaimUser().UserId;

    var doc = await investorsDbContext.InvestorDocuments
      .Include(document => document.Investor)
      .FirstOrDefaultAsync(document => document.InvestorDocumentId == request.Id)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Document not found.");

    // Dual-control: uploader cannot authorise their own upload.
    if (doc.ModifiedBy == currentUserId)
    {
      throw new InvalidDomainOperationException(
        "You cannot authorise a document you uploaded.");
    }

    if (request.Approved && doc.Investor != null)
    {
      // Update the investor's corresponding FICA status on approval.
      switch (doc.DocumentTypeId)
      {
        case (int)Core.Models.Enums.DocumentType.Identity:
          doc.Investor.FicaStatusIdIdentity = FicaStatusVerified;
          break;
        case (int)Core.Models.Enums.DocumentType.ProofOfAddress:
          doc.Investor.FicaStatusIdAddress = FicaStatusVerified;
          break;
        case (int)Core.Models.Enums.DocumentType.TaxDocument:
          doc.Investor.FicaStatusIdTaxNumber = FicaStatusVerified;
          break;
      }

      // Check if all FICA statuses are now verified.
      if (doc.Investor.FicaStatusIdIdentity == FicaStatusVerified
        && doc.Investor.FicaStatusIdAddress == FicaStatusVerified
        && doc.Investor.FicaStatusIdTaxNumber == FicaStatusVerified)
      {
        doc.Investor.FicaVerified = true;
      }
    }

    await investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task AuthoriseBankingDocumentAsync(AuthoriseRejectRequest request)
  {
    int currentUserId = userResolver.GetRequiredClaimUser().UserId;

    var doc = await investorsDbContext.InvestorBankDetailDocuments
      .Include(document => document.InvestorBankDetail)
      .FirstOrDefaultAsync(document => document.InvestorBankDetailDocumentId == request.Id)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Banking document not found.");

    // Dual-control.
    if (doc.ModifiedBy == currentUserId)
    {
      throw new InvalidDomainOperationException(
        "You cannot authorise a banking document you uploaded.");
    }

    if (request.Approved && doc.InvestorBankDetail != null)
    {
      doc.InvestorBankDetail.BankDetailAuthorisedDate = DateTime.UtcNow;
    }

    await investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <summary>
  /// Applies the approved InvestorHistory snapshot fields to the live Investor record.
  /// </summary>
  private async Task ApplyHistoryToInvestorAsync(InvestorHistory history)
  {
    var investor = await investorsDbContext.Investors
      .FirstOrDefaultAsync(inv => inv.InvestorId == history.InvestorId!.Value)
      .ConfigureAwait(false);

    if (investor == null)
    {
      return;
    }

    if (history.FirstName != null) investor.FirstNames = history.FirstName;
    if (history.Surname != null) investor.Surname = history.Surname;
    if (history.IDNo != null) investor.IDNumber = history.IDNo;
    if (history.TaxNumber != null) investor.ForeignTaxNo = history.TaxNumber;
    if (history.AddressLine1 != null) investor.AddressLine1 = history.AddressLine1;
    if (history.AddressLine2 != null) investor.AddressLine2 = history.AddressLine2;
    if (history.City != null) investor.City = history.City;
    if (history.PostalCode != null) investor.PostalCode = history.PostalCode;
    if (history.ProvinceId.HasValue) investor.ProvinceId = history.ProvinceId;
    if (history.CountryId.HasValue) investor.CountryId = history.CountryId;
    if (history.EmailAddress != null) investor.EmailAddress = history.EmailAddress;
    if (history.CellNo != null) investor.CellphoneNo = history.CellNo;
  }
}
