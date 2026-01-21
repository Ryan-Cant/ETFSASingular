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
    /// Returns all Tax Certificates
    /// </summary>
    [HttpGet]
    [Route("GetTaxCertificates")]

    public List<InvestorDocument> GetTaxCertificates([FromUri] int investorId)
    {
      ET.Lib.Security.ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorId);

      return this.GetList(ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList(investorId, (int)DocumentType.TaxCertificate));
    }
  }
}