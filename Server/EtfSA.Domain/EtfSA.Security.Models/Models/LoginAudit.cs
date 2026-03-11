namespace EtfSA.Security.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class LoginAudit
{
  [Key]
  public int LoginAuditId { get; set; }

  public int UserID { get; set; }

  [Column(TypeName = "datetime2")]
  public DateTime LoginDate { get; set; } = DateTime.UtcNow;

  [MaxLength(50)]
  public string? LoginType { get; set; }

  [MaxLength(50)]
  public string? IPAddress { get; set; }

  public bool Success { get; set; }
}
