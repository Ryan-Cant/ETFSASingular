namespace EtfSA.Investors.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Lookup DTO for InvestorHistory entity.
/// </summary>
public class InvestorHistoryLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorHistoryLookup"/> class.
  /// </summary>
  public InvestorHistoryLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorHistoryLookup"/> class from an InvestorHistory entity.
  /// </summary>
  /// <param name="history">The investor history entity.</param>
  public InvestorHistoryLookup(InvestorHistory history)
  {
    InvestorHistoryId = history.InvestorHistoryId;
    InvestorId = history.InvestorId;
    FirstName = history.FirstName;
    Surname = history.Surname;
    IDNo = history.IDNo;
    EmailAddress = history.EmailAddress;
    CellNo = history.CellNo;
    ChangeStatus = history.ChangeStatus;
    ChangeStatusDisplay = GetChangeStatusDisplay(history.ChangeStatus);
    CreateDateTime = history.CreateDateTime;
    AuthDateTime = history.AuthDateTime;
    ChangedByUserName = history.ChangedByUser?.UserName ?? string.Empty;
    AuthorisedByUserName = history.AuthorisedByUser?.UserName ?? string.Empty;
  }

  /// <summary>
  /// Gets or sets the investor history ID.
  /// </summary>
  public int InvestorHistoryId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Display(Name = "Investor")]
  public int? InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the first name.
  /// </summary>
  [Display(Name = "First Name")]
  public string? FirstName { get; set; }

  /// <summary>
  /// Gets or sets the surname.
  /// </summary>
  [Display(Name = "Surname")]
  public string? Surname { get; set; }

  /// <summary>
  /// Gets or sets the ID number.
  /// </summary>
  [Display(Name = "ID Number")]
  public string? IDNo { get; set; }

  /// <summary>
  /// Gets or sets the email address.
  /// </summary>
  [Display(Name = "Email")]
  public string? EmailAddress { get; set; }

  /// <summary>
  /// Gets or sets the cell number.
  /// </summary>
  [Display(Name = "Cell")]
  public string? CellNo { get; set; }

  /// <summary>
  /// Gets or sets the change status.
  /// </summary>
  public int ChangeStatus { get; set; }

  /// <summary>
  /// Gets or sets the change status display text.
  /// </summary>
  [Display(Name = "Status")]
  public string ChangeStatusDisplay { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the create date time.
  /// </summary>
  [Display(Name = "Created")]
  public DateTime CreateDateTime { get; set; }

  /// <summary>
  /// Gets or sets the authorization date time.
  /// </summary>
  [Display(Name = "Authorized")]
  public DateTime? AuthDateTime { get; set; }

  /// <summary>
  /// Gets or sets the changed by user name.
  /// </summary>
  [Display(Name = "Changed By")]
  public string ChangedByUserName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the authorised by user name.
  /// </summary>
  [Display(Name = "Authorised By")]
  public string AuthorisedByUserName { get; set; } = string.Empty;

  private static string GetChangeStatusDisplay(int status)
  {
    return status switch
    {
      0 => "Pending",
      1 => "Authorised",
      2 => "Rejected",
      3 => "Original Record",
      _ => "Unknown"
    };
  }
}
