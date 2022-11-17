namespace ET.Api.Models.Catalogue
{
    public class BankAccountType : APIModelBase
    {
        /// <summary>
        /// Unique Identifier used to identify a Bank Account Type
        /// </summary>
        public int BankAccountTypeID { get; set; }

        /// <summary>
        /// The type of a Bank Account
        /// </summary>
        public string BankAccountTypeName { get; set; }
    }
}