using System;
using System.Collections.Generic;
using System.Text;

namespace ET.Api.Models
{
  public class InvestorForeignTax : APIModelBase
  {
    /// <summary>
    /// Investors Foreign Tax Number.
    /// </summary>
    public string TaxNumber { get; set; }

    /// <summary>
    /// Country Investor has tax number in
    /// </summary>
    public int CountryID { get; set; }
  }
}
