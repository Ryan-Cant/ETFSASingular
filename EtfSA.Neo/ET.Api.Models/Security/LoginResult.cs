namespace ET.Api.Models.Security
{
  using System;
  using System.Collections.Generic;
  using System.Text;
  using ET.Api.Models.Investors;

  public class LoginResult
  {
    public TokenInfo TokenInfo { get; set; }

    public int UserID { get; set; }

    public string UserName { get; set; }

    public string FullName { get; set; }

    public bool Administrator { get; set; }

    public DateTime PasswordChangeDate { get; set; }

    public string EmailAddress { get; set; }

    public string CellNo { get; set; }

    public bool FirstTimeLogin { get; set; }

    public int? InvestorID { get; set; }

    public int? InvestorStatusID { get; set; }

    public int? OTPType { get; set; }

    /// <summary>
    /// The current selected investor for the user.
    /// </summary>
    public InvestorLookup Investor { get; set; }
  }

  public class TokenInfo
  {
    public string AuthToken { get; set; }

    /// <summary>
    /// Gets the no of seconds until the token expires.
    /// </summary>
    public int ExpiresIn { get; set; }
  }
}
