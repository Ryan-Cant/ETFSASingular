using System;
using System.Collections.Generic;
using System.Text;

namespace ET.Api.Models.Investors
{
    public class InvestorTaxDetail : APIModelBase
    {
        /// <summary>
        /// Investors Tax Number.
        /// </summary>
        public string TaxNumber { get; set; }

        public int? DocumentId { get; set; }

        public List<InvestorForeignTax> InvestorForeignTaxes { get; set; } = new List<InvestorForeignTax>();
    }
}
