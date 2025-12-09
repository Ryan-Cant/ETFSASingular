namespace ET.Api.Controllers
{
  using System;
  using System.Web.Http;
  using ET.Api.Models.Investors;
  using ET.Api.Services;
  using ET.Lib.Security;

  [RoutePrefix("api/investor-query")]
  public class InvestorQueryController : ApiController
  {
    /// <summary>
    /// Gets investor details for a specific investor, must be linked to the logged-in investor.
    /// </summary>
    /// <returns></returns>
    [HttpGet()]
    [Route("lookup/{investorId}")]
    public InvestorLookup GetInvestorLookup([FromUri] int investorId)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorId);

      return InvestorQueryService.GetInvestorLookup(investorId);
    }

    /// <summary>
    /// Gets the fica status breakdown for the users selected investor.
    /// </summary>
    /// <returns></returns>
    [HttpGet()]
    [Route("fica-status/{investorId}")]
    public InvestorFicaStatusLookup GetFicaStatus([FromUri] int investorId)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorId);

      return InvestorFicaStatusLookup.Fetch(investorId);
    }
  }
}