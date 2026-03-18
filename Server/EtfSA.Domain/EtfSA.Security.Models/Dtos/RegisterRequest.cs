namespace EtfSA.Security.Models.Dtos;

public class RegisterRequest
{
  public required string FirstName { get; set; }

  public required string Surname { get; set; }

  public required string EmailAddress { get; set; }

  public required string CellNo { get; set; }

  public required string Password { get; set; }

  public int InvestorTypeId { get; set; }

  public int? OtpTypeId { get; set; }

  public bool SendEmailOnly { get; set; }
}
