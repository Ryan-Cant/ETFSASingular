namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class TradeTypeController : APIControllerBase<ETLib.Maintenance.TradeType, ETLib.Maintenance.TradeTypeList, Models.TradeType>
  {

    /// <summary>
    /// Returns all Trade Types
    /// <returns></returns>
    /// <remarks></remarks>
    /// </summary>
    [HttpGet]
    public List<Models.TradeType> GetTradeTypeList()
    {
      return this.GetList(ETLib.Maintenance.TradeTypeList.GetTradeTypeList());
    }
  }
}