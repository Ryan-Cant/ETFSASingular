namespace ET.Api.Models
{
  using Newtonsoft.Json;

  public class ForgotUsername : APIModelBase
  {
    /// <summary>
    /// IDNo of the investor whose username will be sent.
    /// </summary>
    public string IDNo { get; set; }
  }
}
