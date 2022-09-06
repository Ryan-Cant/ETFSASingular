import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';
import { Attributes, List, Model, ModelBase, NeoModel } from '@singularsystems/neo-core';
import Instrument from '../../../Models/Base/Instrument';
import Region from '../../../Models/Catalogue/Region';
import AssetClass from '../../../Models/Catalogue/AssetClass';
import InstrumentProvider from '../../../Models/Base/InstrumentProvider';
import Strategy from '../../../Models/Base/Strategy';
import PortfolioCatalogue from '../../../Models/Catalogue/PortfolioCatalogue';


@NeoModel
export class SearchParams extends ModelBase{
  public instrumentID: number | null = null
  @Attributes.Display("Region")
  public regionID: number | null = null
  @Attributes.Display("Asset Class")
  public assetClassID: number | null = null
  @Attributes.Display("Provider")
  public instrumentProviders: Model.ISelectedItem[] = []
  @Attributes.Display("Strategy")
  public strategyID: number | null = null
}

@NeoModel
export default class ProductsVM extends Views.ViewModelBase {

  constructor(
    taskRunner = AppService.get(Types.Neo.TaskRunner),
    private instrumentApiClient = AppService.get(Types.ApiClients.InstrumentApiClient),
    public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
    public appCache = AppService.get(Types.Services.AppDataCache),
    public oldSiteIntegration = AppService.get(Types.Services.OldSiteIntegration)
  ) {
    super(taskRunner);
  }

  public readonly readonlyInstruments = new List(Instrument)
  public searchParams = new SearchParams()
  public portfolioCatalogue: PortfolioCatalogue | null = null
  public regions = new List(Region)
  public assetClasses = new List(AssetClass)
  public instrumentProviders = new List(InstrumentProvider)
  public strategies = new List(Strategy)

  public async initialise() {
    let result = await this.taskRunner.waitForAll({instruments: this.instrumentApiClient.getTradeableInstrumentList(3), portfolioCatalogue: this.appCache.getPortfolioCatalogue()})
    
    this.readonlyInstruments.set(result.instruments.data)
    this.addNullValueInstrument()

    this.regions = result.portfolioCatalogue.regions
    this.assetClasses = result.portfolioCatalogue.assetClasses
    this.instrumentProviders = result.portfolioCatalogue.instrumentProviders
    this.strategies = result.portfolioCatalogue.strategies

    this.clearFilters() // mark searchParams as old to show/hide clear filter button
  }

  public addNullValueInstrument() {
    let instrument = new Instrument()
    instrument.instrumentID = -1
    instrument.instrumentName = "All"
    this.readonlyInstruments.unshift(instrument)
  }

  public get filteredList() {
    let searchListResult = Array.from(this.readonlyInstruments)
    
    if (this.searchParams.regionID !== null) {
      searchListResult = searchListResult.filter(i => {
        return i.regionID === this.searchParams.regionID
      })
    }
    
    if (this.searchParams.assetClassID !== null) {
      searchListResult = searchListResult.filter(i => {
        return i.assetClassID === this.searchParams.assetClassID
      })
    }

    if (this.searchParams.strategyID !== null) {
      searchListResult = searchListResult.filter(i => {
        return i.strategyID === this.searchParams.strategyID
      })
    }

    if (this.searchParams.instrumentID !== null && this.searchParams.instrumentID !== -1) {
        searchListResult = searchListResult.filter(i => {
          return i.instrumentID === this.searchParams.instrumentID
        })
    }
    
    if (this.searchParams.instrumentProviders.length > 0) {
      console.log(this.searchParams.instrumentProviders)
      searchListResult = searchListResult.filter(c => {
        return this.searchParams.instrumentProviders.find(i => i.id === c.instrumentProviderID)
      })
    }

    return searchListResult.filter(c => c.instrumentID !== -1)
  }

  public clearFilters() {
   this.searchParams = new SearchParams()
   this.searchParams.markOld(true)
  }

}