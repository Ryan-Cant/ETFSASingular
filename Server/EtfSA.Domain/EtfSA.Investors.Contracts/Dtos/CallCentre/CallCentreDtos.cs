namespace EtfSA.Investors.Contracts.Dtos.CallCentre;

using System;

/// <summary>
/// Response DTO for a user comment.
/// </summary>
public class UserCommentDto
{
  public int UserCommentId { get; set; }

  public int InvestorId { get; set; }

  public string InvestorName { get; set; } = string.Empty;

  public int UserId { get; set; }

  public string OperatorName { get; set; } = string.Empty;

  public int CallTypeId { get; set; }

  public string CallTypeName { get; set; } = string.Empty;

  public string Comment { get; set; } = string.Empty;

  public DateTime CommentDate { get; set; }
}

/// <summary>
/// Request DTO for creating or updating a user comment.
/// </summary>
public class SaveUserCommentRequest
{
  public int? UserCommentId { get; set; }

  public int InvestorId { get; set; }

  public int CallTypeId { get; set; }

  public string Comment { get; set; } = string.Empty;
}

/// <summary>
/// Field-level change diff between an InvestorHistory snapshot and the live Investor.
/// </summary>
public class InvestorChangeDetailDto
{
  public string FieldName { get; set; } = string.Empty;

  public string? OldValue { get; set; }

  public string? NewValue { get; set; }

  public bool HasChanged { get; set; }
}

/// <summary>
/// Summary DTO for a pending investor change (InvestorHistory record).
/// </summary>
public class InvestorHistoryDto
{
  public int InvestorHistoryId { get; set; }

  public int? InvestorId { get; set; }

  public string InvestorName { get; set; } = string.Empty;

  public string ChangedByName { get; set; } = string.Empty;

  public DateTime CreateDateTime { get; set; }

  public int ChangeStatus { get; set; }

  public string? AuthorisedByName { get; set; }

  public DateTime? AuthDateTime { get; set; }
}

/// <summary>
/// Request DTO for authorising or rejecting a pending item.
/// </summary>
public class AuthoriseRejectRequest
{
  public int Id { get; set; }

  public bool Approved { get; set; }

  public string? Reason { get; set; }
}

/// <summary>
/// DTO for a document awaiting authorisation.
/// </summary>
public class DocumentAuthorisationDto
{
  public int InvestorDocumentId { get; set; }

  public int InvestorId { get; set; }

  public string InvestorName { get; set; } = string.Empty;

  public string DocumentTypeName { get; set; } = string.Empty;

  public string? DocumentName { get; set; }

  public int ModifiedBy { get; set; }

  public string UploadedByName { get; set; } = string.Empty;

  public DateTime ModifiedOn { get; set; }
}

/// <summary>
/// DTO for a banking document awaiting authorisation.
/// </summary>
public class BankingDocAuthorisationDto
{
  public int InvestorBankDetailDocumentId { get; set; }

  public int InvestorBankDetailId { get; set; }

  public int InvestorId { get; set; }

  public string InvestorName { get; set; } = string.Empty;

  public string BankName { get; set; } = string.Empty;

  public string AccountNo { get; set; } = string.Empty;

  public string DocumentTypeName { get; set; } = string.Empty;

  public string? DocumentName { get; set; }

  public int ModifiedBy { get; set; }

  public string UploadedByName { get; set; } = string.Empty;

  public DateTime ModifiedOn { get; set; }
}

/// <summary>
/// Investor search result for call centre.
/// </summary>
public class InvestorSearchResultDto
{
  public int InvestorId { get; set; }

  public string FirstName { get; set; } = string.Empty;

  public string Surname { get; set; } = string.Empty;

  public string? IDNo { get; set; }

  public string? EmailAddress { get; set; }

  public string? CellNo { get; set; }

  public int InvestorStatusId { get; set; }

  public string InvestorStatusName { get; set; } = string.Empty;
}
