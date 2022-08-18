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
export class SearchParams extends ModelBase {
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
    private config = AppService.get(Types.Config),
    private instrumentApiClient = AppService.get(Types.ApiClients.InstrumentApiClient),
    public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
    public appCache = AppService.get(Types.Services.AppDataCache),
    public oldSiteIntegration = AppService.get(Types.Services.OldSiteIntegration)
  ) {
    super(taskRunner);
  }

  public readonlyInstruments = new List(Instrument)
  public filteredInstuments: Instrument[] | null = null;
  public researchPageUrl = this.config.researchPageUrl
  public searchParams = new SearchParams()
  public portfolioCatalogue: PortfolioCatalogue | null = null
  public regions = new List(Region) 
  public assetClasses = new List(AssetClass) 
  public instrumentProviders = new List(InstrumentProvider)
  public strategies = new List(Strategy)

  public async initialise() {
    let result = await this.taskRunner.waitForAll({instruments: this.instrumentApiClient.getTradeableInstrumentList(3), portfolioCatalogue: this.appCache.getPortfolioCatalogue()})
    this.readonlyInstruments.set(result.instruments.data)

    this.regions = result.portfolioCatalogue.regions
    this.assetClasses = result.portfolioCatalogue.assetClasses
    this.instrumentProviders = result.portfolioCatalogue.instrumentProviders
    this.strategies = result.portfolioCatalogue.strategies
  }

  public onFilterChange() {
    this.searchParams.instrumentID = null

    this.filteredInstuments = this.readonlyInstruments.filter(c => 
        (!this.searchParams.regionID || c.regionID === this.searchParams.regionID) &&
        (!this.searchParams.assetClassID || c.assetClassID === this.searchParams.assetClassID) &&
        (!this.searchParams.strategyID || c.strategyID === this.searchParams.strategyID) &&
        (!this.searchParams.instrumentProviders || this.searchParams.instrumentProviders.find(i => i.id === c.instrumentProviderID))
    )
  }

  public onSeachInputSelect() {
    this.clearFilters()
    this.searchParams.instrumentID && (this.filteredInstuments = this.readonlyInstruments.filter(c => c.instrumentID === this.searchParams.instrumentID))
  }

  public clearFilters() {
    this.filteredInstuments = null
    this.searchParams.assetClassID = null
    this.searchParams.regionID = null
    this.searchParams.strategyID = null
    this.searchParams.instrumentProviders = []
  }
}