using System;
using System.Web.Http;
using ET.Api.Models.Investors;
using ET.Api.Services;

namespace ET.Api.Controllers
{
  [RoutePrefix("api/investor-query")]
  public class InvestorQueryController : ApiController
  {
    /// <summary>
    /// Gets investor details for the users selected investor.
    /// </summary>
    /// <returns></returns>
    [HttpGet()]
    [Route("lookup")]
    public InvestorLookup GetInvestorLookup()
    {
      var investorId = ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID ?? throw new InvalidOperationException("No investor selected");

      return InvestorQueryService.GetInvestorLookup(investorId);
    }

    /// <summary>
    /// Gets investor details for a specific investor, must be linked to the logged-in investor.
    /// </summary>
    /// <returns></returns>
    [HttpGet()]
    [Route("lookup/{investorId}")]
    public InvestorLookup GetInvestorLookup([FromUri] int investorId)
    {
      var investorIdInternal = ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID ?? throw new InvalidOperationException("No investor selected");

      // TODO: Check if investorId being passed in is linked to the current identity's investorId, if not throw exception
      investorIdInternal = investorId;

      return InvestorQueryService.GetInvestorLookup(investorIdInternal);
    }

    /// <summary>
    /// Gets the fica status breakdown for the users selected investor.
    /// </summary>
    /// <returns></returns>
    [HttpGet()]
    [Route("fica-status")]
    public InvestorFicaStatusLookup GetFicaStatus()
    {
      var investorId = ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID ?? throw new InvalidOperationException("No investor selected");

      return InvestorFicaStatusLookup.Fetch(investorId);
    }
  }
}