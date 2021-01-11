namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using Microsoft.AspNetCore.Mvc;

  public class InvestorDocumentController : APIControllerBase<ETLib.Investors.InvestorDocument, ETLib.Investors.InvestorDocumentList, Models.InvestorDocument>
  {
    /// <summary>
    /// This method returns the Investor document based  on the guiString passed as a parameter
    /// </summary>
    [Route("api/[controller]/GetInvestorDocument/{guid}")]
    [HttpGet]
    public Models.InvestorDocument GetInvestorDocument(string guidString)
    {
      return this.GetItem(ETLib.Investors.InvestorDocumentList.GetInvestorDocumentList(Guid.Parse(guidString)).FirstOrDefault());
    }

    /// <summary>
    /// Returns all Investor Documents
    /// </summary>
    [Route("api/[controller]/GetInvestorDocumentList")]
    [HttpGet]
    public List<Models.InvestorDocument> GetInvestorDocumentList()
    {
      return this.GetList(ETLib.Investors.InvestorDocumentList.GetInvestorDocumentList());
    }
  }
}