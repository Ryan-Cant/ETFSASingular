import { EnumHelper, NeoModel } from '@singularsystems/neo-core';
import { TimeRange } from '../Models/Portfolio/GraphDataCriteria';
import { AppService, Types } from '../Services/AppService';
import ETInvestorVMBase from './ETInvestorVMBase';

export enum DashboardViewType {
    ETPs = "etps"
}

EnumHelper.decorateEnum(DashboardViewType, d => {
    d.describe(DashboardViewType.ETPs, "ETPs");
})

@NeoModel
export default class DashboardVM extends ETInvestorVMBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient)
    ) {
        super(taskRunner);
    }

    public viewType: DashboardViewType | null = null;

    public async initialise() {
        //await this.investorService.getPortfolioAsync();
    }

    public setLineGraphTimeRange(timeRange: TimeRange) {
        const data = this.investorService.portfolioData!;
        if (timeRange !== data.graphCriteria.timeRange) {
            data.graphCriteria.timeRange = timeRange;
            data.fetchGraphData()
        }
    }
}