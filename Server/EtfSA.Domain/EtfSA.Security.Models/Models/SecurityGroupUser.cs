namespace EtfSA.Security.Models.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EtfSA.Core.Models.Models;

public class SecurityGroupUser
{
  [Key]
  public int SecurityGroupUserId { get; set; }

  public int SecurityGroupId { get; set; }

  [ForeignKey(nameof(SecurityGroupId))]
  public SecurityGroup? SecurityGroup { get; set; }

  public int UserId { get; set; }

  [ForeignKey(nameof(UserId))]
  public User? User { get; set; }
}
