namespace EtfSA.Security.Models.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class SecurityGroupRole
{
  [Key]
  public int SecurityGroupRoleId { get; set; }

  public int SecurityGroupId { get; set; }

  [ForeignKey(nameof(SecurityGroupId))]
  public SecurityGroup? SecurityGroup { get; set; }

  public int SecurityRoleId { get; set; }

  [ForeignKey(nameof(SecurityRoleId))]
  public SecurityRole? SecurityRole { get; set; }
}
