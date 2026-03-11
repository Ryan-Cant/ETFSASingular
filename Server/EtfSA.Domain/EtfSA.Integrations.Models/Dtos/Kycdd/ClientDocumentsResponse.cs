namespace EtfSA.Integrations.Models.Dtos.Kycdd;

using System.Text.Json.Serialization;

/// <summary>
/// Response containing all KYCDD documents collected for a client.
/// </summary>
public class ClientDocumentsResponse
{
  /// <summary>Gets or sets the client's identity document.</summary>
  [JsonPropertyName("identity_document")]
  public Document? IdentityDocument { get; set; }

  /// <summary>Gets or sets the client's banking documents.</summary>
  [JsonPropertyName("banking_documents")]
  public Document? BankingDocuments { get; set; }

  /// <summary>Gets or sets the client's proof of address document.</summary>
  [JsonPropertyName("proof_of_address")]
  public Document? ProofOfAddress { get; set; }

  /// <summary>Gets or sets the client's proof of tax document.</summary>
  [JsonPropertyName("proof_of_tax")]
  public Document? ProofOfTax { get; set; }

  /// <summary>Gets or sets the third-party debit authority PDF.</summary>
  [JsonPropertyName("3rd_party_debit_authority_pdf")]
  public Document? ThirdPartyDebitAuthority { get; set; }

  /// <summary>Gets or sets the client KYC report document.</summary>
  [JsonPropertyName("client_kyc_report")]
  public Document? ClientKycReport { get; set; }

  /// <summary>Gets or sets the ETFSA investor hub terms and conditions PDF.</summary>
  [JsonPropertyName("etfsa_investor_hub_terms_and_conditions_pdf")]
  public Document? EtfsaInvestorHubTerms { get; set; }

  /// <summary>Gets or sets the entity banking document.</summary>
  [JsonPropertyName("entity_banking_document")]
  public Document? EntityBankingDocument { get; set; }

  /// <summary>Gets or sets the SARS VAT documents.</summary>
  [JsonPropertyName("sars_vat_documents")]
  public Document? SarsVatDocuments { get; set; }

  /// <summary>Gets or sets the CIPC documents.</summary>
  [JsonPropertyName("cipc_documents")]
  public Document? CipcDocuments { get; set; }

  /// <summary>Gets or sets the trust letter of authority document.</summary>
  [JsonPropertyName("trust_letter_of_authority")]
  public Document? TrustLetterOfAuthority { get; set; }

  /// <summary>Gets or sets the trust deed document.</summary>
  [JsonPropertyName("trust_deed")]
  public Document? TrustDeed { get; set; }

  /// <summary>Gets or sets the overall verification status.</summary>
  [JsonPropertyName("status")]
  public string Status { get; set; } = string.Empty;
}
