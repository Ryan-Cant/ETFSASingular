namespace EtfSA.Security.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class EmailVerification
{
  [Key]
  public int EmailVerificationId { get; set; }

  [Required]
  [MaxLength(255)]
  public required string EmailAddress { get; set; }

  public int EmailVerificationTypeID { get; set; }

  public int PrimaryKeyID { get; set; }

  [MaxLength(100)]
  public string? Salt { get; set; }

  [Column(TypeName = "datetime2")]
  public DateTime? VerifiedDate { get; set; }

  [Column(TypeName = "datetime2")]
  public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
