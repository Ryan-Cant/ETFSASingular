namespace EtfSA.Security.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Email
{
  [Key]
  public int EmailId { get; set; }

  [Required]
  [MaxLength(255)]
  public required string ToEmailAddress { get; set; }

  [Required]
  [MaxLength(500)]
  public required string Subject { get; set; }

  [Required]
  public required string EmailBody { get; set; }

  [Column(TypeName = "datetime2")]
  public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

  [Column(TypeName = "datetime2")]
  public DateTime? SentDate { get; set; }
}
