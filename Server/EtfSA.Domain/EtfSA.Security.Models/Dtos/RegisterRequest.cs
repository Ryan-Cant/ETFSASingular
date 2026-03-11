namespace EtfSA.Security.Models.Dtos;

public class RegisterRequest
{
  public string FirstName { get; set; } = string.Empty;

  public string Surname { get; set; } = string.Empty;

  public string EmailAddress { get; set; } = string.Empty;

  public string CellNo { get; set; } = string.Empty;

  public string Password { get; set; } = string.Empty;

  public int InvestorTypeId { get; set; }

  public int? OtpTypeId { get; set; }

  public bool SendEmailOnly { get; set; }
}
