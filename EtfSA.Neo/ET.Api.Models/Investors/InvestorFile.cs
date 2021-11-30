namespace ET.Api.Models.Investors
{
  using System;
  using System.Collections.Generic;
  using System.Text;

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
  }
}