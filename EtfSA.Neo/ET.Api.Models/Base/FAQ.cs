namespace ET.Api.Models
{
  public class FAQ : APIModelBase
  {
    /// <summary>
    /// Unique Identifier used to identify a FAQ
    /// </summary>
    public int FAQID { get; set; }

    /// <summary>
    /// Frequently asked Question
    /// </summary>
    public string Question { get; set; }

    /// <summary>
    /// Answer to Frequently asked question.
    /// </summary>
    public string Answer { get; set; }
  }
}