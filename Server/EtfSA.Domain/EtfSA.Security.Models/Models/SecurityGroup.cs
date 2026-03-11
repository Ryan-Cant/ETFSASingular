namespace EtfSA.Security.Models.Models;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class SecurityGroup
{
  [Key]
  public int SecurityGroupId { get; set; }

  [Required]
  [MaxLength(100)]
  public required string SecurityGroupName { get; set; }

  public ICollection<SecurityGroupRole> SecurityGroupRoles { get; set; } = [];

  public ICollection<SecurityGroupUser> SecurityGroupUsers { get; set; } = [];
}
