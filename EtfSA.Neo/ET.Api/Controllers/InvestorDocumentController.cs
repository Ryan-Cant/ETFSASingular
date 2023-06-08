namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Web.Http;
  using ET.Api.Models;
  using ET.Api.Models.Enums;
  using ET.Api.Models.Investors;

  [RoutePrefix("api/investor-document")]

  public class InvestorDocumentController : APIControllerBase<ET.Lib.Investors.InvestorDocument, ET.Lib.Investors.InvestorDocumentList, InvestorDocument>
  {
    /// <summary>
    /// This method returns the Investor document based  on the guiString passed as a parameter
    /// </summary>
    [HttpGet]
    [Route("GetInvestorDocument")]
    public InvestorDocument GetInvestorDocument(string guidString)
    {
      return GetItem(ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList(Guid.Parse(guidString)).FirstOrDefault());
    }

    /// <summary>
    /// Returns all Tax Certificates
    /// </summary>
    [HttpGet]
    [Route("GetTaxCertificates")]

    public List<InvestorDocument> GetTaxCertificates()
    {
      var investorId = ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID ?? throw new InvalidDomainOperationException("Investor linked user requred.");

      return GetList(ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList(investorId, (int)DocumentType.TaxCertificate));
    }
  }
}