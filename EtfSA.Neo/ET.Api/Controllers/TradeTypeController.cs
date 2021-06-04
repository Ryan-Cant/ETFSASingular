namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class TradeTypeController : APIControllerBase<ET.Lib.Maintenance.TradeType, ET.Lib.Maintenance.TradeTypeList, Models.TradeType>
  {

    /// <summary>
    /// Returns all Trade Types
    /// <returns></returns>
    /// <remarks></remarks>
    /// </summary>
    [HttpGet]
    public List<Models.TradeType> GetTradeTypeList()
    {
      return this.GetList(ET.Lib.Maintenance.TradeTypeList.GetTradeTypeList());
    }
  }
}