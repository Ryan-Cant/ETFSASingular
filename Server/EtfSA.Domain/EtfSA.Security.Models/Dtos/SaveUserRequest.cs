namespace EtfSA.Security.Models.Dtos;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class SaveUserRequest
{
  public int? UserId { get; set; }

  [Required, MaxLength(100)]
  public string UserName { get; set; } = string.Empty;

  [Required, MaxLength(200)]
  public string EmailAddress { get; set; } = string.Empty;

  [Required, MaxLength(100)]
  public string FirstName { get; set; } = string.Empty;

  [Required, MaxLength(100)]
  public string LastName { get; set; } = string.Empty;

  public bool IsActive { get; set; } = true;

  public string? Password { get; set; }

  public List<int> SecurityGroupIds { get; set; } = new();
}
