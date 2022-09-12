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
export class FilterCriteria extends ModelBase{

  public instrumentID: number | null = null

  @Attributes.Display("Region")
  public regionID: number | null = null

  @Attributes.Display("Asset Class")
  public assetClassID: number | null = null

  @Attributes.NoTracking()
  public instrumentProviders: Model.ISelectedItem[] = []
  
  @Attributes.Display("Provider")
  public instrumentProviderIDs: number[] = []

  @Attributes.Display("Strategy")
  public strategyID: number | null = null
}

@NeoModel
export default class ProductsVM extends Views.ViewModelBase {

  constructor(
    taskRunner = AppService.get(Types.Neo.TaskRunner),
    private instrumentApiClient = AppService.get(Types.ApiClients.InstrumentApiClient),
    public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
    public appDataCache = AppService.get(Types.Services.AppDataCache),
    public oldSiteIntegration = AppService.get(Types.Services.OldSiteIntegration),
    public investorService = AppService.get(Types.Services.CurrentInvestorService),
  ) {
    super(taskRunner);
  }

  public readonly readonlyInstruments = new List(Instrument)
  public filterCriteria = new FilterCriteria()
  public portfolioCatalogue: PortfolioCatalogue | null = null
  public regions = new List(Region)
  public assetClasses = new List(AssetClass)
  public instrumentProviders = new List(InstrumentProvider)
  public strategies = new List(Strategy)

  public async initialise() {
    const portfolioTypeID = this.investorService.investorData?.selectedPortfolio?.portfolioTypeID
    let result = await this.taskRunner.waitForAll({instruments: this.instrumentApiClient.getTradeableInstrumentList(portfolioTypeID!), portfolioCatalogue: this.appDataCache.getPortfolioCatalogue()})
    
    this.readonlyInstruments.set(result.instruments.data)
    this.appendSelectAllInstrument()

    this.regions = result.portfolioCatalogue.regions
    this.assetClasses = result.portfolioCatalogue.assetClasses
    this.instrumentProviders = result.portfolioCatalogue.instrumentProviders
    this.strategies = result.portfolioCatalogue.strategies

    this.clearFilterCriteria()
  }

  public appendSelectAllInstrument() {
    let instrument = new Instrument()

    instrument.instrumentID = -1
    instrument.instrumentName = "All"
    this.readonlyInstruments.unshift(instrument)
  }

  public get filteredList() {
    let searchListResult = Array.from(this.readonlyInstruments)
    
    if (this.filterCriteria.regionID !== null) {
      searchListResult = searchListResult.filter(i => {
        return i.regionID === this.filterCriteria.regionID
      })
    }
    
    if (this.filterCriteria.assetClassID !== null) {
      searchListResult = searchListResult.filter(i => {
        return i.assetClassID === this.filterCriteria.assetClassID
      })
    }

    if (this.filterCriteria.strategyID !== null) {
      searchListResult = searchListResult.filter(i => {
        return i.strategyID === this.filterCriteria.strategyID
      })
    }

    if (this.filterCriteria.instrumentID !== null && this.filterCriteria.instrumentID !== -1) {
        searchListResult = searchListResult.filter(i => {
          return i.instrumentID === this.filterCriteria.instrumentID
        })
    }

    if (this.filterCriteria.instrumentProviders.length > 0) {
      searchListResult = searchListResult.filter(c => {
        return this.filterCriteria.instrumentProviders.find(i => i.id === c.instrumentProviderID)
      })
    }

    return this.filterCriteria.isSelfDirty ? searchListResult.filter(c => c.instrumentID !== -1) : [] 
  }

  public clearFilterCriteria() {
    this.filterCriteria = new FilterCriteria()
    this.filterCriteria.markOld(true)
  }

  public onItemSelect () {
    this.filterCriteria.instrumentID = null
    this.filterCriteria.isSelfDirty = true

    if (!this.filterCriteria.regionID && !this.filterCriteria.assetClassID && !this.filterCriteria.strategyID && this.filterCriteria.instrumentProviders.length === 0) {
      this.filterCriteria.isSelfDirty = false
    }
}
}