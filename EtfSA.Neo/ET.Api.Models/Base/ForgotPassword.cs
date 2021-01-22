namespace ET.Api.Models
{
  public class ForgotPassword : APIModelBase
  {
    /// <summary>
    /// Email address that the Reset password request should be sent to.
    /// </summary>
    public string EmailAddress { get; set; }
  }
}