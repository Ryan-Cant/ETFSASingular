namespace ET.Api.Models.Security
{
  using System;
  using System.Collections.Generic;
  using System.Text;

  public class LoginResult
  {
    public TokenInfo TokenInfo { get; set; }

    public int UserID { get; set; }

    public string UserName { get; set; }

    public string FullName { get; set; }

    public bool Administrator { get; set; }

    public DateTime PasswordChangeDate { get; set; }

    public string EmailAddress { get; set; }

    public bool FirstTimeLogin { get; set; }

    public int InvestorID { get; set; }
  }

  public class TokenInfo
  {
    public string AuthToken { get; set; }

    public DateTime ExpiryDate { get; set; }
  }
}
