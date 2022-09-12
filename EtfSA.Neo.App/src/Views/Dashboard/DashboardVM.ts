import { EnumHelper, List, NeoModel } from '@singularsystems/neo-core';
import AppPortfolioData from '../../Models/Portfolio/AppPortfolioData';
import { IGraphData } from '../../Models/Portfolio/GraphData';
import Distribution from '../../Models/Reporting/Distribution';
import { AppService, Types } from '../../Services/AppService';
import ETInvestorVMBase from '../ETInvestorVMBase';
import ProductsVM from '../Investor/Trades/ProductsVM';
import SwitchVM from "../Investor/Trades/SwitchVM";
import WithdrawCashVM from '../Investor/Trades/WithdrawCashVM';
import Dashboard from './Dashboard';

export enum DashboardViewType {
    ETPs = "etps",
    Withdrawal = "withdrawal",
    Switch = "switch",
    Distributions = "distributions",
    Products = "products"
}

EnumHelper.decorateEnum(DashboardViewType, d => {
    d.describe(DashboardViewType.ETPs, "ETPs");
    d.describe(DashboardViewType.Withdrawal, "Withdrawal");
    d.describe(DashboardViewType.Switch, "Switch");
    d.describe(DashboardViewType.Distributions, "Distribution");
    d.describe(DashboardViewType.Products, "Products");
})

@NeoModel
export default class DashboardVM extends ETInvestorVMBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public reportingApiClient = AppService.get(Types.ApiClients.ReportingApiClient),
        private config = AppService.get(Types.Config),
        public oldSiteIntegration = AppService.get(Types.Services.OldSiteIntegration)

    ) {
        super(taskRunner);
    }

    public viewType: DashboardViewType | null = null;
    public instrumentGraphData: IGraphData | null = null;
    public distributions = new List(Distribution);

    public researchPageUrl = this.config.researchPageUrl

    public showInstrumentGraphData(data: AppPortfolioData, instrumentCode: string) {
        this.instrumentGraphData = data.getGraphData(instrumentCode);
        if (!this.instrumentGraphData) {
            this.notifications.showMessage("Graph", "Graph data not available for this instrument.");
        }
    }

    public async initialise() { }

    public withdrawCashVM : WithdrawCashVM | null = null;
    public switchVM : SwitchVM | null = null;
    public productsVM : ProductsVM | null = null;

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

    public async fetchDistributions() {
        if (this.distributions !== null) {
            const portfolioType = this.investorService.investorData?.selectedPortfolio?.portfolioType
            const result = await this.taskRunner.waitFor(this.reportingApiClient.getDistributionList(portfolioType!));
    
            this.distributions.set(result.data)
        }
    }

    public async fetchProducts () {
        this.productsVM = this.registerViewModel(ProductsVM)

        if (this.portfolioBalance !== null) {
            await this.productsVM.initialise();
        }
        else {
            this.navigation.navigateToView(Dashboard)
        }
    }
}