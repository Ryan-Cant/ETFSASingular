import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';
import { List, NeoModel } from '@singularsystems/neo-core';
import Instrument from '../../../Models/Base/Instrument';

@NeoModel
export default class ProductsVM extends Views.ViewModelBase {

  constructor(
    taskRunner = AppService.get(Types.Neo.TaskRunner),
    private config = AppService.get(Types.Config),
    private instrumentApiClient = AppService.get(Types.ApiClients.InstrumentApiClient),
    public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient)
  ) {
    super(taskRunner);
  }

  public instruments = new List(Instrument)
  public instrument = new Instrument()
  public researchPageUrl = this.config.oldSitePath

  public async initialise() {
    var instrumentResult = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(3))
    this.instruments.set(instrumentResult.data)
  }

}
