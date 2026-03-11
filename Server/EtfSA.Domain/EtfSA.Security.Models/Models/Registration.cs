namespace EtfSA.Security.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Registration
{
  [Key]
  public int RegistrationId { get; set; }

  public Guid RecordUID { get; set; } = Guid.NewGuid();

  [Required]
  [MaxLength(100)]
  public required string FirstName { get; set; }

  [Required]
  [MaxLength(100)]
  public required string Surname { get; set; }

  [Required]
  [MaxLength(255)]
  public required string EmailAddress { get; set; }

  public byte[]? Password { get; set; }

  public byte[]? Salt { get; set; }

  [MaxLength(10)]
  public string? OTP { get; set; }

  [Column(TypeName = "datetime2")]
  public DateTime? OTPExpiryDate { get; set; }

  public int InvestorTypeID { get; set; }

  public int? OTPTypeID { get; set; }

  [MaxLength(20)]
  public string? CellNo { get; set; }

  [Column(TypeName = "datetime2")]
  public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

  public bool Activated { get; set; }

  public bool SendEmailOnly { get; set; }

  public int FailedOtpCount { get; set; }
}
