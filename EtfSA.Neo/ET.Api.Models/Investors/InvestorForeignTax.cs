using System;
using System.Collections.Generic;
using System.Text;
using ET.Api.Models.Enums;

namespace ET.Api.Models.Investors
{
    public class InvestorForeignTax : APIModelBase
    {
        /// <summary>
        /// Existing id.
        /// </summary>
        public int InvestorForeignTaxID { get; set; }

        /// <summary>
        /// Investors Foreign Tax Number.
        /// </summary>
        public string TaxNumber { get; set; }

        /// <summary>
        /// Country Investor has tax number in
        /// </summary>
        public int CountryID { get; set; }

        /// <summary>
        /// Tracking state used only for updating foreign tax details.
        /// </summary>
        public TrackingState TrackingState { get; set; }
    }
}
