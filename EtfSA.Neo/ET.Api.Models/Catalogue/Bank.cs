namespace ET.Api.Models.Catalogue
{
    public class Bank : APIModelBase
    {
        /// <summary>
        /// Unique Identifier used to identify a Bank
        /// </summary>
        public int BankID { get; set; }

        /// <summary>
        /// Name of the Bank
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// Default Branch code.
        /// </summary>
        public string DefaultBranchCode { get; set; }
    }
}