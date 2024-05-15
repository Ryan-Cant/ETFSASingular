import { DateUtils, EnumHelper, FileUtils, NeoModel } from '@singularsystems/neo-core';
import { IGraphData } from '../../Models/Portfolio/GraphData';
import StatementCriteria from "../../Models/Portfolio/StatementCriteria";
import { AppService, Types } from '../../Services/AppService';
import ETInvestorVMBase from '../ETInvestorVMBase';
import SwitchVM from "../Investor/Trades/SwitchVM";
import WithdrawCashVM from '../Investor/Trades/WithdrawCashVM';
import Dashboard from './Dashboard';
import GraphDataCriteria, { TimeRange } from '../../Models/Portfolio/GraphDataCriteria';

export enum DashboardViewType {
    Withdrawal = "withdrawal",
    Switch = "switch",
    Distributions = "distributions"
}

EnumHelper.decorateEnum(DashboardViewType, d => {
    d.describe(DashboardViewType.Withdrawal, "Withdrawal");
    d.describe(DashboardViewType.Switch, "Switch");
    d.describe(DashboardViewType.Distributions, "Distribution");
});

@NeoModel
export default class DashboardVM extends ETInvestorVMBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public reportingApiClient = AppService.get(Types.ApiClients.ReportingApiClient),
        public investorService = AppService.get(Types.Services.CurrentInvestorService),
        public portfolioApiClient = AppService.get(Types.ApiClients.PortfolioApiClient)
    ) {
        super(taskRunner);
    }

    public viewType: DashboardViewType | null = null;
    public instrumentGraphData: IGraphData | null = null;
    public instrumentGraphCriteria = new GraphDataCriteria();
    public withdrawCashVM: WithdrawCashVM | null = null;
    public switchVM: SwitchVM | null = null;
    public statementCriteria: StatementCriteria | null = null;
    public readonly shareCashZAR = "SHARECASHZAR";
    public portfolioData = this.investorService.portfolioData;
    public instrumentGraphTask = AppService.get(Types.Neo.TaskRunner);

    public async initialise() { }

    public showInstrumentGraphData(instrumentCode: string, isModelPortfolio: boolean = false) {
        
        if (this.portfolioData) {
            if (isModelPortfolio) {
                instrumentCode = this.portfolioData.getInstrumentName(instrumentCode) ?? '';
            }

            if (instrumentCode) {
                this.instrumentGraphData = this.portfolioData!.getGraphData(instrumentCode);
                this.instrumentGraphCriteria.seriesId = instrumentCode;
                this.instrumentGraphCriteria.timeRange = this.portfolioData.graphCriteria.timeRange;
            }
        }

        if (!this.instrumentGraphData) {
            this.notifications.showMessage("Graph", "Graph data not available for this instrument.");
        }
    }

    public async setLineGraphTimeRange(timeRange: TimeRange) {
        if (timeRange !== this.instrumentGraphCriteria.timeRange) {
            this.instrumentGraphCriteria.timeRange = timeRange;
            this.instrumentGraphData = await this.portfolioData!.getGraphDataForInstrument(this.instrumentGraphTask, this.instrumentGraphCriteria)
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
            this.navigation.navigateToView(Dashboard);
        }
    }

    public async beginSwitch(instrumentCode: string) {
        this.switchVM = this.registerViewModel(SwitchVM);
        if (this.portfolioBalance !== null) {
            var currentInstrument = this.portfolioBalance.instruments.find(c => c.instrumentCode === instrumentCode) ?? null;
            await this.switchVM.load(currentInstrument);
        }
        else {
            this.navigation.navigateToView(Dashboard);
        }
    }

    public setDistributionExportCriteria() {
        this.statementCriteria = new StatementCriteria();
        var today = DateUtils.today();
        this.statementCriteria.endDate = DateUtils.monthEnd(today);
        this.statementCriteria.startDate = DateUtils.monthStart(today);
        this.statementCriteria!.portfolioTypeId = this.investorService.portfolioData!.portfolio.portfolioTypeID;
    }

    public downloadDistributionReport() {
        if (this.statementCriteria) {
            this.taskRunner.run("Fetching distributions", async () => {
                const response = await this.reportingApiClient.getDistributionReport(this.statementCriteria!.toQueryObject());
                FileUtils.showSaveFile(response);
                this.statementCriteria = null;
            });
        }
    }

    public beginViewStatement(portfolioTypeID?: number) {
        var today = DateUtils.today();

        this.investorService.toggleDocumentPanel();
        this.statementCriteria = new StatementCriteria();

        if (portfolioTypeID) {
            this.statementCriteria.portfolioTypeId = portfolioTypeID;
            this.statementCriteria.endDate = DateUtils.monthEnd(today);
            this.statementCriteria.startDate = DateUtils.monthStart(today);
            this.investorService.investorData?.documentsVM.statementCriteria.mapFrom(this.statementCriteria);
            this.investorService.investorData?.documentsVM.panelController.forward("Statement");
        }
    }
}