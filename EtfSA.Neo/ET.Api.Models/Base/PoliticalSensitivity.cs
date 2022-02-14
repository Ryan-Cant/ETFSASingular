namespace ET.Api.Models
{
  public class PoliticalSensitivity : APIModelBase
  {
    /// <summary>
    /// Unique Identifier used to identify a political sensitivity
    /// </summary>
    public int PoliticalSensitivityID { get; set; }

    /// <summary>
    /// Investor ID
    /// </summary>
    public int InvestorID { get; set; }

    /// <summary>
    /// Indicates whether the investor is associated with a DPIP or FPPO
    /// </summary>
    public bool AssociatedInd { get; set; }

    /// <summary>
    /// Which jurisdiction the investor is involved in
    /// </summary>
    public string Jurisdiction { get; set; }

    /// <summary>
    /// How long the investor has been associated at the time of signing
    /// </summary>
    public string Duration { get; set; }

    /// <summary>
    /// The year the investor became associated
    /// </summary>
    public string Year { get; set; }

    /// <summary>
    /// The position of the investor
    /// </summary>
    public string Position { get; set; }
  }
}