namespace EtfSA.Security.Models.Dtos;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class SaveUserRequest
{
  public int? UserId { get; set; }

  [MaxLength(100)]
  public required string UserName { get; set; }

  [MaxLength(200)]
  public required string EmailAddress { get; set; }

  [MaxLength(100)]
  public required string FirstName { get; set; }

  [MaxLength(100)]
  public required string LastName { get; set; }

  public bool IsActive { get; set; } = true;

  public string? Password { get; set; }

  public List<int> SecurityGroupIds { get; set; } = new();
}
