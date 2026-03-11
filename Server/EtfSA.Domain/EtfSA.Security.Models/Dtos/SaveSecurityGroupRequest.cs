namespace EtfSA.Security.Models.Dtos;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class SaveSecurityGroupRequest
{
  public int? SecurityGroupId { get; set; }

  [Required, MaxLength(100)]
  public string SecurityGroupName { get; set; } = string.Empty;

  public List<int> RoleIds { get; set; } = new();
  public List<int> UserIds { get; set; } = new();
}
