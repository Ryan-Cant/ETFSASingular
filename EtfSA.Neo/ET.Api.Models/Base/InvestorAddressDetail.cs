namespace ET.Api.Models
{

  public class InvestorAddressDetail : APIModelBase
  {
    /// <summary>
    /// Investor ID.
    /// </summary>
    public int InvestorID { get; set; }

    /// <summary>
    /// Unique identifier defining the Country of Residence of the investor.
    /// </summary>
    public int CountryID { get; set; }

    /// <summary>
    /// Unique identifier that identify a Province from the province table
    /// </summary>
    public int ProvinceID { get; set; }

    /// <summary>
    /// Complex or building address line
    /// </summary>
    public string AddressLine1 { get; set; }

    /// <summary>
    /// First Address Line.
    /// </summary>
    public string AddressLine2 { get; set; }

    /// <summary>
    /// Second Address Line.
    /// </summary>
    public string AddressLine3 { get; set; }

    /// <summary>
    /// City of Residence.
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Suburb of Residence.
    /// </summary>
    public string Suburb { get; set; }

    /// <summary>
    /// Postal Code
    /// </summary>
    public string PostalCode { get; set; }
  }
}
