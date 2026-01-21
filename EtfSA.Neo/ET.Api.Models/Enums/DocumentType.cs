namespace ET.Api.Models.Enums
{
  /// <summary>
  /// Defines the types of customer documents imported by KYCDD or inserted in the admin app and used across the system for verification
  /// </summary>
  public enum DocumentType
  {
    Identity = 1,
    ProofOfAddress = 2,
    BankStatement = 3,
    ProofOfBankingDetail = 4,
    TaxDocument = 5,
    DebitOrderAuthority = 8,
    ThirdPartyDebitOrderAuthority = 9,
    TaxCertificate = 11
  }
}