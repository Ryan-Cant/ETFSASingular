namespace ET.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Http;
    using ET.Api.Models.Investors;

    public class InvestorDocumentController : APIControllerBase<ET.Lib.Investors.InvestorDocument, ET.Lib.Investors.InvestorDocumentList, InvestorDocument>
  {
    /// <summary>
    /// This method returns the Investor document based  on the guiString passed as a parameter
    /// </summary>
    [HttpGet]
    public InvestorDocument GetInvestorDocument(string guidString)
    {
      return GetItem(ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList(Guid.Parse(guidString)).FirstOrDefault());
    }

    /// <summary>
    /// Returns all Investor Documents
    /// </summary>
    [HttpGet]
    public List<InvestorDocument> GetInvestorDocumentList()
    {
      return GetList(ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList());
    }
  }
}