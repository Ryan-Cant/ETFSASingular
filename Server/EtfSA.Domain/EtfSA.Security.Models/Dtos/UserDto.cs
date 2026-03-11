namespace EtfSA.Security.Models.Dtos;

using System;
using System.Collections.Generic;

public class UserDto
{
  public int UserId { get; set; }
  public string UserName { get; set; } = string.Empty;
  public string EmailAddress { get; set; } = string.Empty;
  public string FirstName { get; set; } = string.Empty;
  public string LastName { get; set; } = string.Empty;
  public bool IsActive { get; set; }
  public DateTime? LastLoginDate { get; set; }
  public bool FirstTimeLogin { get; set; }
  public List<int> SecurityGroupIds { get; set; } = new();
}
