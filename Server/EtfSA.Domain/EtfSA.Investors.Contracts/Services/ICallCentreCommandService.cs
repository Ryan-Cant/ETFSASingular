namespace EtfSA.Investors.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Investors.Contracts.Dtos.CallCentre;

/// <summary>
/// Command service for call centre operations.
/// </summary>
public interface ICallCentreCommandService
{
  /// <summary>
  /// Creates or updates a user comment.
  /// </summary>
  Task<UserCommentDto> SaveUserCommentAsync(SaveUserCommentRequest request);

  /// <summary>
  /// Deletes a user comment.
  /// </summary>
  Task DeleteUserCommentAsync(int userCommentId);

  /// <summary>
  /// Authorises or rejects a pending investor change (InvestorHistory record).
  /// Enforces dual-control: the authorising user must differ from the user who created the change.
  /// If approved, applies the snapshot fields to the live Investor record.
  /// </summary>
  Task AuthoriseInvestorChangeAsync(AuthoriseRejectRequest request);

  /// <summary>
  /// Authorises or rejects an investor document.
  /// Enforces dual-control: the authorising user must differ from the user who uploaded the document.
  /// On approval, updates the investor's corresponding FICA status field.
  /// </summary>
  Task AuthoriseDocumentAsync(AuthoriseRejectRequest request);

  /// <summary>
  /// Authorises or rejects a banking detail document.
  /// Enforces dual-control: the authorising user must differ from the uploader.
  /// On approval, stamps BankDetailAuthorisedDate on the parent InvestorBankDetail.
  /// </summary>
  Task AuthoriseBankingDocumentAsync(AuthoriseRejectRequest request);
}
