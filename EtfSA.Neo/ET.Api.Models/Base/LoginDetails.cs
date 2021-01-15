namespace ET.Api.Models
{
  public class LoginDetails : APIModelBase
  {
    public string UserName { get; set; }
    public string Password { get; set; }
  }
}