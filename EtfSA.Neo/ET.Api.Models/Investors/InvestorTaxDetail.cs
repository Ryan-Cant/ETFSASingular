namespace ET.Api.Models.Investors
{
  using System.Collections.Generic;

  public class InvestorTaxDetail : APIModelBase
  {
    public int InvestorId { get; set; }
    /// <summary>
    /// Investors Tax Number.
    /// </summary>
    public string TaxNumber { get; set; }

    public int? DocumentId { get; set; }

    public List<InvestorForeignTax> InvestorForeignTaxes { get; set; } = new List<InvestorForeignTax>();
  }
}
