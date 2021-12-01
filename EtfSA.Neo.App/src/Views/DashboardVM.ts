import { NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../Services/AppService';
import ETInvestorVMBase from './ETInvestorVMBase';

@NeoModel
export default class DashboardVM extends ETInvestorVMBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    ) {
        super(taskRunner);
    }

    public hasLoaded = false;

    public async initialise() {
        //await this.taskRunner.waitFor(this.investorService.getPortfolioAsync());
        this.hasLoaded = true;
    }
}