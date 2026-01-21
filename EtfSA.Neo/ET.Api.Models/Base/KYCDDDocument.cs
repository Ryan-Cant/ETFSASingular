namespace ET.Api.Models.Base
{
  using Newtonsoft.Json;

  public class KYCDDDocument
  {
    [JsonProperty("client_doc_id")]
    public string ClientDocID { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("link")]
    public string Link { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("desc")]
    public string Desc { get; set; }
  }
}
