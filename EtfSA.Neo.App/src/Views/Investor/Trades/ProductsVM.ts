import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';
import { Attributes, List, ModelBase, NeoModel } from '@singularsystems/neo-core';
import Instrument from '../../../Models/Base/Instrument';
import PortfolioCatalogue from '../../../Models/Catalogue/PortfolioCatalogue';
import { observable } from 'mobx';
import Region from '../../../Models/Catalogue/Region';
import AssetClass from '../../../Models/Catalogue/AssetClass';
import InstrumentProvider from '../../../Models/Base/InstrumentProvider';
import Strategy from '../../../Models/Base/Strategy';

@NeoModel
export class SearchParams extends ModelBase{
  public instrumentID: number | null = null
  @Attributes.Display("Region")
  public regionID: number | null = null
  @Attributes.Display("Asset Classes")
  public assetClassID: number | null = null
  @Attributes.Display("Providers")
  public instrumentProviderID: number | null = null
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
    public appCache = AppService.get(Types.Services.AppDataCache)
  ) {
    super(taskRunner);
  }

  public readonlyInstruments = new List(Instrument)
  public filteredInstuments: Instrument[] | null = null;
  public instrument = new Instrument()
  public researchPageUrl = this.config.researchPageUrl
  public searchParams = new SearchParams()
  public regions = new List(Region) 
  public assetClasses = new List(AssetClass) 
  public instrumentProviders = new List(InstrumentProvider)
  public strategies = new List(Strategy)

  public async initialise() {
    let x = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(3))
    this.readonlyInstruments.set(x.data)

    let a = await this.taskRunner.waitFor(this.appCache.getPortfolioCatalogue())

    this.regions = a.regions
    this.assetClasses = a.assetClasses
    this.instrumentProviders = a.instrumentProviders
    this.strategies = a.strategies
  }

  public onItemChange() {
    console.log(this.searchParams)
    this.filteredInstuments = this.readonlyInstruments.filter(c => 
      c.instrumentID === this.searchParams.instrumentID || 
      c.regionID === this.searchParams.regionID ||
      c.assetClassID === this.searchParams.assetClassID ||
      c.instrumentProviderID === this.searchParams.instrumentProviderID ||
      c.strategyID === this.searchParams.strategyID)
  }
}