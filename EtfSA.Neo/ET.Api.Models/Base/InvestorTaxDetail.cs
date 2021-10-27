using System;
using System.Collections.Generic;
using System.Text;

namespace ET.Api.Models
{
  public class InvestorTaxDetail : APIModelBase
  {
    /// <summary>
    /// Investors Tax Number.
    /// </summary>
    public string TaxNumber { get; set; }


    public ICollection<InvestorForeignTax> InvestorForeignTaxes { get; set; } = new List<InvestorForeignTax>();

  }
}
