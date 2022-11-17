namespace ET.Api.Models.Base.Portfolio
{
    public class PortfolioType : APIModelBase
    {
        /// <summary>
        /// Unique identifier used to identify a Portfolio Type
        /// </summary>
        public int PortfolioTypeID { get; set; }

        /// <summary>
        /// A type of Portfolio
        /// </summary>
        public string PortfolioTypeName { get; set; }
        public bool TaxFree { get; set; }
    }
}