namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Web;
  using System.Web.Http;
  using ET.Api.Models;
  using ET.Api.Models.Catalogue;

  [RoutePrefix("api/catalogue")]
  public class CatalogueController: ApiController
  {
    /// <summary>
    /// Gets data used on the portfolio pages.
    /// </summary>
    [HttpGet()]
    [Route("portfolio-catalogue")]
    public PortfolioCatalogue GetPortfolioCatalogue()
    {
      return new PortfolioCatalogue()
      {
        AssetClasses = APIHelpers.BuildList<AssetClass>(Lib.CommonData.Lists.ROAssetClassList),
        Regions = APIHelpers.BuildList<Region>(Lib.CommonData.Lists.RORegionList),
      };
    }
  }
}