import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';
import { List, NeoModel } from '@singularsystems/neo-core';
import Instrument from '../../../Models/Base/Instrument';


export class SerachParams {
  public selectedInstrumentID: Number | null = null;
  public regionID: Number | null = null;
  public assetClassID: Number | null = null;
  public instrumentProviderID: Number | null = null;
  public strategyID: Number | null = null;
}

@NeoModel
export default class ProductsVM extends Views.ViewModelBase {

  constructor(
    taskRunner = AppService.get(Types.Neo.TaskRunner),
    private config = AppService.get(Types.Config),
    private instrumentApiClient = AppService.get(Types.ApiClients.InstrumentApiClient),
    public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
    public appDataCache = AppService.get(Types.Services.AppDataCache),
  ) {
    super(taskRunner);
  }

  public roInstruments = new List(Instrument)
  public instruments: Instrument[] | null = null;
  public instrument = new Instrument()
  public researchPageUrl = this.config.researchPageUrl
  private serachParams = new SerachParams()

  public async initialise() {
    var instrumentResult = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(3))
    this.roInstruments.set(instrumentResult.data)
  }

  public onItemSelected() {
    console.log(this.serachParams)
    let filteredList = this.roInstruments.filter(c => 
      (this.serachParams.selectedInstrumentID && c.instrumentID === this.serachParams.selectedInstrumentID) &&
      (this.serachParams.regionID && c.regionID === this.serachParams.regionID) &&
      (this.serachParams.assetClassID && c.assetClassID === this.serachParams.assetClassID) &&
      (this.serachParams.instrumentProviderID && c.instrumentProviderID === this.serachParams.instrumentProviderID) &&
      (this.serachParams.strategyID && c.strategyID === this.serachParams.strategyID))

      this.instruments = filteredList
  }
}