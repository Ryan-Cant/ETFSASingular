namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Web;
  using System.Web.Http;
  using ET.Api.Models.Investors;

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

      return InvestorLookup.Fetch(investorId);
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