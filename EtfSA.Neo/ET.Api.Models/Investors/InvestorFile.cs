namespace ET.Api.Models.Investors
{
  public class InvestorFile
  {
    public string DocumentName { get; set; }

    public byte[] Document { get; set; }

    public static InvestorFile FetchLatest(int investorId, Enums.DocumentType documentType)
    {
      return Singular.CommandProc.GetObject<InvestorFile>("GetProcs.[getInvestorDocument.Latest]", new
      {
        InvestorID = investorId,
        DocumentTypeID = (int)documentType
      });
    }

    public static InvestorFile FetchDocument(int investorId, int documentID, int DocumentType)
    {
      return Singular.CommandProc.GetObject<InvestorFile>("GetProcs.[getDocument]", new { 
        InvestorID = investorId,
        DocumentType = DocumentType,
        DocumentID = documentID
      });
    }
  }
}