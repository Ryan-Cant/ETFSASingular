namespace ET.Api.Models.Catalogue
{
  using System;
  using System.Collections.Generic;
  using System.Text;

  public class PortfolioCatalogue
  {
    public IEnumerable<AssetClass> AssetClasses { get; set; }

    public IEnumerable<Region> Regions { get; set; }
  }
}