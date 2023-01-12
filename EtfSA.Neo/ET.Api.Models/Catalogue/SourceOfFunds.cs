namespace ET.Api.Models.Catalogue
{
  public class SourceOfFunds : APIModelBase
  {
    /// <summary>
    /// Unique identifier for source of funds
    /// </summary>
    public int SourceOfFundsID { get; set; }

    /// <summary>
    /// The name of the source of funds
    /// </summary>
    public string SourceOfFundsName { get; set; }

    /// <summary>
    /// Indicates whether or not the source of funds requires additional info
    /// </summary>
    public bool RequiresAdditionalInfo { get; set; }

    /// <summary>
    /// The placeholder text to display in an input field in the front end
    /// </summary>
    public string AdditionalInfoPrompt { get; set; }
  }
}
