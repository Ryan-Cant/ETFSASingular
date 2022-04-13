import { EnumHelper, NeoModel } from '@singularsystems/neo-core';
import InstrumentApiClient from '../../ApiClients/InstrumentApiClient';
import AppPortfolioData from '../../Models/Portfolio/AppPortfolioData';
import { IGraphData } from '../../Models/Portfolio/GraphData';
import PortfolioType from '../../Models/Registration/PortfolioType';
import { AppService, Types } from '../../Services/AppService';
import ETInvestorVMBase from '../ETInvestorVMBase';
import WithdrawCashVM from '../Investor/Sales/WithdrawCashVM';

export enum DashboardViewType {
    ETPs = "etps",
    Withdraw = "withdraw"
}

EnumHelper.decorateEnum(DashboardViewType, d => {
    d.describe(DashboardViewType.ETPs, "ETPs");
    d.describe(DashboardViewType.Withdraw, "Withdraws")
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

    public instrumentGraphData: IGraphData | null = null;

    public showInstrumentGraphData(data: AppPortfolioData, instrumentCode: string) {
        this.instrumentGraphData = data.getGraphData(instrumentCode);
        if (!this.instrumentGraphData) {
            this.notifications.showMessage("Graph", "Graph data not available for this instrument.");
        }
    }

    public async initialise() {

    }

    public beginInvest() {
        this.oldSiteIntegration.redirect("products");
    }

    // Withdrawals
    public withdrawCashVM : WithdrawCashVM | null = null;

    public async beginWithdraw(instrumentCode: string) {
        this.withdrawCashVM = new WithdrawCashVM();
        this.withdrawCashVM.instrumentCode = instrumentCode.toString();
        var currentInstrument = this.portfolioBalance?.instruments.find(c => c.instrumentCode === instrumentCode) ?? null;
        this.withdrawCashVM?.setPortfolioInstrumentBalance(currentInstrument);
        await this.withdrawCashVM.initialise();
        // this.withdrawCashVM.setInstrumentInfo(this.portfolioBalance!);
    }
}