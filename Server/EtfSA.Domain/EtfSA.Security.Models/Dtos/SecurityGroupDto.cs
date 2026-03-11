namespace EtfSA.Security.Models.Dtos;

using System.Collections.Generic;

public class SecurityGroupDto
{
  public int SecurityGroupId { get; set; }
  public string SecurityGroupName { get; set; } = string.Empty;
  public List<int> RoleIds { get; set; } = new();
  public List<int> UserIds { get; set; } = new();
}
