namespace ET.Api
{
  public class APIValidationMessage
  {
    public string ValidationCategory { get; set; } = "Error";
    public string PrimaryProperty { get; set; }
    public string Detail { get; set; }
  }
}