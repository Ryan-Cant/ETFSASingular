namespace EtfSA.Security.Models.Dtos;

public class TokenInfoDto
{
  public string AuthToken { get; set; } = string.Empty;

  public int ExpiresIn { get; set; }
}
