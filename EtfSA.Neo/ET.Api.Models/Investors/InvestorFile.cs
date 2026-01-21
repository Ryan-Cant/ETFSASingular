namespace ET.Api.Models.Investors
{
  public class InvestorFile
  {
    public string DocumentName { get; set; }

    public byte[] Document { get; set; }

    /// <summary>
    /// Fetches the latest document of the specified type for an investor.
    /// </summary>
    /// <param name="investorId">The unique identifier of the investor.</param>
    /// <param name="documentType">The type of document to retrieve.</param>
    /// <returns>The latest matching investor document, or null if none found.</returns>
    public static InvestorFile FetchLatest(int investorId, Enums.DocumentType documentType)
    {
      return Singular.CommandProc.GetObject<InvestorFile>("GetProcs.[getInvestorDocument.Latest]", new
      {
        InvestorID = investorId,
        DocumentTypeID = (int)documentType
      });
    }

    /// <summary>
    /// Fetches a specific document for an investor by document ID and type.
    /// </summary>
    /// <param name="investorId">The unique identifier of the investor.</param>
    /// <param name="documentID">The unique identifier of the document.</param>
    /// <param name="DocumentType">The type identifier of the document.</param>
    /// <returns>The requested investor document, or null if not found.</returns>
    public static InvestorFile FetchDocument(int investorId, int documentID, int DocumentType)
    {
      return Singular.CommandProc.GetObject<InvestorFile>("GetProcs.[getDocument]", new
      {
        InvestorID = investorId,
        DocumentType = DocumentType,
        DocumentID = documentID
      });
    }
  }
}