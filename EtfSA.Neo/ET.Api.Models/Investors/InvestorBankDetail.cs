namespace ET.Api.Models.Investors
{
    using System;

    public class InvestorBankDetail : APIModelBase
    {
        public int InvestorID { get; set; }
        /// <summary>
        /// Related Bank ID from the Banks Object.
        /// </summary>
        public int BankID { get; set; }

        /// <summary>
        /// Investors Bank Account NUmber.
        /// </summary>
        public string AccountNo { get; set; }

        /// <summary>
        /// Bank Account Type from the BankAccountTypes object.
        /// </summary>
        public int BankAccountTypeID { get; set; }

        /// <summary>
        /// Bank Branch Code.
        /// </summary>
        public string BranchCode { get; set; }

        /// <summary>
        /// Account holder first name
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Account holder surname
        /// </summary>
        public string Surname { get; set; }

        public bool IsThirdParty { get; set; }

        /// <summary>
        /// Third parties ID No
        /// </summary>
        public string ThirdPartyIDNo { get; set; }

        /// <summary>
        /// Third parties debit authority document ID
        /// </summary>
        public int? DocumentID { get; set; }

        public int FicaStatus { get; set; }

        public string RejectedReason { get; set; }
    }
}