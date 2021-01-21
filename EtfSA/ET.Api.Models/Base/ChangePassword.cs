namespace ET.Api.Models
{
  public class ChangePassword : APIModelBase
  {
    /// <summary>
    /// Current User Password.
    /// Must match current user password
    /// </summary>
    public string OldPassword { get; set; }

    /// <summary>
    /// New user Password.
    /// Must be different from Current password.
    /// </summary>
    public string NewPassword { get; set; }
  }
}