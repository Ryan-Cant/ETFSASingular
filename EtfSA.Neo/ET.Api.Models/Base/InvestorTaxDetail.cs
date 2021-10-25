using System;
using System.Collections.Generic;
using System.Text;

namespace ET.Api.Models.Base
{
  class InvestorTaxDetail
  {
    /// <summary>
    /// Investors Tax Number.
    /// </summary>
    public string TaxNumber { get; set; }

    /// <summary>
    /// Country Investor has tax number in
    /// </summary>
    public int CountyID { get; set; }

    /// <summary>
    /// Investors Tax Document ID
    /// </summary>
    public int DocumentID { get; set; }
  }
}
