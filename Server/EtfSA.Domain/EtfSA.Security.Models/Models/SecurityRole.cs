namespace EtfSA.Security.Models.Models;

using System.ComponentModel.DataAnnotations;

public class SecurityRole
{
  [Key]
  public int SecurityRoleId { get; set; }

  [Required]
  [MaxLength(100)]
  public required string SecurityRoleName { get; set; }
}
