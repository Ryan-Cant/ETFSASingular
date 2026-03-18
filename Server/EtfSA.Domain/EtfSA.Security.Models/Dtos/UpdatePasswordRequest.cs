namespace EtfSA.Security.Models.Dtos;

public class UpdatePasswordRequest
{
  public required string QueryString { get; set; }

  public required string NewPassword { get; set; }
}
