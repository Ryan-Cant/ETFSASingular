namespace EtfSA.Security.Models.Dtos;

using System;

public class LoginResponse
{
  public TokenInfoDto TokenInfo { get; set; } = new();

  public int UserID { get; set; }

  public string UserName { get; set; } = string.Empty;

  public string FullName { get; set; } = string.Empty;

  public bool Administrator { get; set; }

  public DateTime? PasswordChangeDate { get; set; }

  public string EmailAddress { get; set; } = string.Empty;

  public string CellNo { get; set; } = string.Empty;

  public int OtpType { get; set; }

  public bool FirstTimeLogin { get; set; }

  public int? InvestorID { get; set; }

  public InvestorLookupDto? Investor { get; set; }
}
