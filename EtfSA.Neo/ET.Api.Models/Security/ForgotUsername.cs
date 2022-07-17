using Newtonsoft.Json;

namespace ET.Api.Models
{
  public class ForgotUsername: APIModelBase
  {
    /// <summary>
    /// IDNo of the investor whose username will be sent.
    /// </summary>
    public string IDNo { get; set; }

    /// <summary>
    /// Email Address of the investor whose username will be sent.
    /// </summary>
    [JsonIgnore]
    public string EmailAddress { get; set; }

    /// <summary>
    /// Username of the investor.
    /// </summary>
    [JsonIgnore]
    public string Username { get; set; }
  }
}
