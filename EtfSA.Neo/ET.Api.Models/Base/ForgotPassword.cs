namespace ET.Api.Models
{
  public class ForgotPassword : APIModelBase
  {
    /// <summary>
    /// Username of the investor whose password will be reset.
    /// </summary>
    public string Username { get; set; }
  }
}