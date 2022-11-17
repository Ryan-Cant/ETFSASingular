namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Catalogue;

    public class TradeTypeController : APIControllerBase<ET.Lib.Maintenance.TradeType, ET.Lib.Maintenance.TradeTypeList, TradeType>
  {

    /// <summary>
    /// Returns all Trade Types
    /// <returns></returns>
    /// <remarks></remarks>
    /// </summary>
    [HttpGet]
    public List<TradeType> GetTradeTypeList()
    {
      return this.GetList(ET.Lib.Maintenance.TradeTypeList.GetTradeTypeList());
    }
  }
}