using Newtonsoft.Json;

namespace ET.Api.Models
{
  public class ForgotUsername: APIModelBase
  {
    /// <summary>
    /// IDNo of the investor whose username will be sent.
    /// </summary>
    public string IDNo { get; set; }
  }
}
