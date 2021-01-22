namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Web.Http;

  public class InvestorDocumentController : APIControllerBase<ETLib.Investors.InvestorDocument, ETLib.Investors.InvestorDocumentList, Models.InvestorDocument>
  {
    /// <summary>
    /// This method returns the Investor document based  on the guiString passed as a parameter
    /// </summary>
    [HttpGet]
    public Models.InvestorDocument GetInvestorDocument(string guidString)
    {
      return GetItem(ETLib.Investors.InvestorDocumentList.GetInvestorDocumentList(Guid.Parse(guidString)).FirstOrDefault());
    }

    /// <summary>
    /// Returns all Investor Documents
    /// </summary>
    [HttpGet]
    public List<Models.InvestorDocument> GetInvestorDocumentList()
    {
      return GetList(ETLib.Investors.InvestorDocumentList.GetInvestorDocumentList());
    }
  }
}