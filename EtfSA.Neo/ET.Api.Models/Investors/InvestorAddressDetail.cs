using System.ComponentModel.DataAnnotations;

namespace ET.Api.Models.Investors
{

    public class InvestorAddressDetail : APIModelBase
    {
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
        [Required]
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Second Address Line.
        /// </summary>
        public string AddressLine3 { get; set; }

        /// <summary>
        /// City of Residence.
        /// </summary>
        [Required]
        public string City { get; set; }

        /// <summary>
        /// Suburb of Residence.
        /// </summary>
        [Required]
        public string Suburb { get; set; }

        /// <summary>
        /// Postal Code
        /// </summary>
        [Required]
        public string PostalCode { get; set; }

        /// <summary>
        /// Document Id
        /// </summary>
        public int? DocumentId { get; set; }
    }
}
