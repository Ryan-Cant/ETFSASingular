import { NeoModel } from '@singularsystems/neo-core';
import InvestorFicaStatusLookup from '../../Models/Investors/InvestorFicaStatusLookup';
import { AppService, Types } from '../../Services/AppService';
import ETInvestorVMBase from '../ETInvestorVMBase';

@NeoModel
export default class InvestorProfileVM extends ETInvestorVMBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private investorQueryApiClient = AppService.get(Types.ApiClients.InvestorQueryApiClient)) {

        super(taskRunner);
    }

    public ficaStatuses: InvestorFicaStatusLookup | null = null;

    public async initialise() {

        const result = await this.taskRunner.waitFor(this.investorQueryApiClient.getFicaStatus());
        this.ficaStatuses = InvestorFicaStatusLookup.fromJSObject<InvestorFicaStatusLookup>(result.data);
    }
}