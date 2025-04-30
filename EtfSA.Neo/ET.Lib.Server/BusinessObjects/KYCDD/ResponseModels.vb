Imports Newtonsoft.Json

Namespace ResponseModels
  Public Class InsertClientResponse
    Public Property client_id As String
    Public Property status As String
  End Class

  Public Class ClientURLResponse
    Public Property url As String
  End Class

  Public Class Document
    Public Property client_doc_id As String
    Public Property name As String
    Public Property link As String
    Public Property type As String
    Public Property desc As String
  End Class

  Public Class ClientDocumentsResponse
    Public Property identity_document As Document
    Public Property banking_documents As Document
    Public Property proof_of_address As Document
    Public Property proof_of_tax As Document
    <JsonProperty("3rd_party_debit_authority_pdf")>
    Public Property thirdPartyDebitAuthority As Document
    Public Property client_kyc_report As Document
    <JsonProperty("etfsa_investor_hub_terms_and_conditions_pdf")>
    Public Property etfsaInvestorHubTerms As Document
    Public Property entity_banking_document As Document
    Public Property sars_vat_documents As Document
    Public Property cipc_documents As Document
    Public Property trust_letter_of_authority As Document
    Public Property trust_deed As Document
    Public Property status As String
  End Class
End Namespace