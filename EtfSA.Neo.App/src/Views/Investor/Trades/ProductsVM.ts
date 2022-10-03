import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';
import { Attributes, EnumHelper, List, Model, ModelBase, NeoModel } from '@singularsystems/neo-core';
import Instrument from '../../../Models/Base/Instrument';
import PortfolioCatalogue from '../../../Models/Catalogue/PortfolioCatalogue';
import PurchaseVM from './PurchaseVM';
import ProductView from './Product';
import { PortfolioInstrumentBalance } from '../../../Models/Portfolio/PortfolioBalance';

export enum ProductViewType {
  Buys = "buys",
}

EnumHelper.decorateEnum(ProductViewType, d => {
  d.describe(ProductViewType.Buys, "Buys");
})

@NeoModel
export class FilterCriteria extends ModelBase {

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
    private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    private config = AppService.get(Types.Config),

  ) {
    super(taskRunner);
  }

  public readonly readonlyInstruments = new List(Instrument)
  public filterCriteria = new FilterCriteria()
  public portfolioCatalogue: PortfolioCatalogue | null = null
  public researchPageUrl = this.config.researchPageUrl
  public viewType: ProductViewType | null = null;
  public purchaseVM: PurchaseVM | null = null;

  public async initialise() {
    const portfolioTypeID = this.investorService.investorData?.selectedPortfolio?.portfolioTypeID
    let result = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(portfolioTypeID!))

    this.readonlyInstruments.set(result.data)
    this.appendSelectAllInstrument()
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

    searchListResult = searchListResult.filter(i =>
      (!this.filterCriteria.instrumentID || (i.instrumentID === this.filterCriteria.instrumentID || this.filterCriteria.instrumentID === -1)) &&
      (!this.filterCriteria.regionID || i.regionID === this.filterCriteria.regionID) &&
      (!this.filterCriteria.assetClassID || i.assetClassID === this.filterCriteria.assetClassID) &&
      (!this.filterCriteria.strategyID || i.strategyID === this.filterCriteria.strategyID) &&
      (this.filterCriteria.instrumentProviders.length === 0 || this.filterCriteria.instrumentProviders.find(c => c.id === i.instrumentProviderID))
    )

    return this.filterCriteria.isSelfDirty ? searchListResult.filter(c => c.instrumentID !== -1) : []
  }

  public clearFilterCriteria() {
    this.filterCriteria = new FilterCriteria()
    this.filterCriteria.markOld(true)
  }

  public onItemSelect(test: boolean = false) {
    if (!test) {
      this.filterCriteria.instrumentID = null
    }
    this.filterCriteria.isSelfDirty = true

    if (!this.filterCriteria.regionID && !this.filterCriteria.assetClassID && !this.filterCriteria.strategyID && this.filterCriteria.instrumentProviders.length === 0) {
      this.filterCriteria.isSelfDirty = false
    }
  }

  public async beginBuy(instrumentCode: string) {

    this.purchaseVM = this.registerViewModel(PurchaseVM);
    
    if (instrumentCode !== null) {
      var currentInstrument = this.readonlyInstruments.find(c => c.instrumentCode === instrumentCode);

      this.purchaseVM.instruments = this.readonlyInstruments
      this.viewType = ProductViewType.Buys
      await this.purchaseVM.load(currentInstrument!);
    }
    else {
      this.navigation.navigateToView(ProductView)
    }
  }
}