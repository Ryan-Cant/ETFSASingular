import { DateUtils, EnumHelper, FileUtils, NeoModel } from '@singularsystems/neo-core';
import AppPortfolioData from '../../Models/Portfolio/AppPortfolioData';
import { IGraphData } from '../../Models/Portfolio/GraphData';
import StatementCriteria from "../../Models/Portfolio/StatementCriteria";
import { AppService, Types } from '../../Services/AppService';
import ETInvestorVMBase from '../ETInvestorVMBase';
import SwitchVM from "../Investor/Trades/SwitchVM";
import WithdrawCashVM from '../Investor/Trades/WithdrawCashVM';
import Dashboard from './Dashboard';

export enum DashboardViewType {
    ETPs = "etps",
    Withdrawal = "withdrawal",
    Switch = "switch",
    Distributions = "distributions"
}

EnumHelper.decorateEnum(DashboardViewType, d => {
    d.describe(DashboardViewType.ETPs, "ETPs");
    d.describe(DashboardViewType.Withdrawal, "Withdrawal");
    d.describe(DashboardViewType.Switch, "Switch");
    d.describe(DashboardViewType.Distributions, "Distribution");
})

@NeoModel
export default class DashboardVM extends ETInvestorVMBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public reportingApiClient = AppService.get(Types.ApiClients.ReportingApiClient)
    ) {
        super(taskRunner);
    }

    public viewType: DashboardViewType | null = null;
    public instrumentGraphData: IGraphData | null = null;
    public withdrawCashVM: WithdrawCashVM | null = null;
    public switchVM: SwitchVM | null = null;
    public distributionExportCriteria: StatementCriteria | null = null;
    public readonly shareCashZAR = "SHARECASHZAR"

    public async initialise() { }

    public showInstrumentGraphData(data: AppPortfolioData, instrumentCode: string) {
        this.instrumentGraphData = data.getGraphData(instrumentCode);

        if (!this.instrumentGraphData) {
            this.notifications.showMessage("Graph", "Graph data not available for this instrument.");
        }
    }
    
    public async beginWithdraw(instrumentCode: string) {
        this.withdrawCashVM = this.registerViewModel(WithdrawCashVM);
        if (this.portfolioBalance !== null) {
            var currentInstrument = this.portfolioBalance?.instruments.find(c => c.instrumentCode === instrumentCode) ?? null;
                this.withdrawCashVM!.setPortfolioInstrumentBalance(currentInstrument);
                await this.withdrawCashVM.initialise();
        }
        else {
            this.navigation.navigateToView(Dashboard)
        }
    }
    
    public async beginSwitch(instrumentCode: string) {
        this.switchVM = this.registerViewModel(SwitchVM);
        if (this.portfolioBalance !== null) {
            var currentInstrument = this.portfolioBalance.instruments.find(c => c.instrumentCode === instrumentCode) ?? null;
            await this.switchVM.load(currentInstrument);
        }
        else {
            this.navigation.navigateToView(Dashboard)
        }
    }

    public setDistributionExportCriteria() {
        this.distributionExportCriteria = new StatementCriteria();
        var today = DateUtils.today();
        this.distributionExportCriteria.endDate = DateUtils.monthEnd(today);
        this.distributionExportCriteria.startDate = DateUtils.monthStart(today);
        this.distributionExportCriteria!.portfolioTypeId = this.investorService.portfolioData!.portfolio.portfolioTypeID;
    }

    public downloadDistributionReport() {
        if (this.distributionExportCriteria) {
            this.taskRunner.run("Fetching distributions", async () => {
                const response = await this.reportingApiClient.getDistributionReport(this.distributionExportCriteria!.toQueryObject());
                FileUtils.showSaveFile(response);
                this.distributionExportCriteria = null;
            });
        }
    }
}