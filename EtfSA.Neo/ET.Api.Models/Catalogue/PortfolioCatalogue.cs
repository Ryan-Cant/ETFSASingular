namespace ET.Api.Models.Catalogue
{
  using System.Collections.Generic;
  using ET.Api.Models.Instruments;

  public class PortfolioCatalogue
  {
    public IEnumerable<AssetClass> AssetClasses { get; set; }

    public IEnumerable<Region> Regions { get; set; }

    public IEnumerable<InstrumentProvider> InstrumentProviders { get; set; }

    public IEnumerable<Strategy> Strategies { get; set; }

    public IEnumerable<SourceOfFunds> SourceOfFunds { get; set; }
  }
}