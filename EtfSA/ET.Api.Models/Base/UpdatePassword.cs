namespace ET.Api.Models
{
  public class UpdatePassword : APIModelBase
  {
    /// <summary>
    /// The Query String that is included in the URL supplied in the Forgot Password Email.
    /// </summary>
    public string QueryString { get; set; }
    /// <summary>
    /// The user's new password.
    /// </summary>
    public string NewPassword { get; set; }
  }
}