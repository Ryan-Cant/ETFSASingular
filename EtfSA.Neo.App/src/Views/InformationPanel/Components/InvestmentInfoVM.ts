import { NeoModel } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import { InfoPanelController } from "../../../App/Components/InfoPanel";
import { NotificationDuration } from "../../../Models/Enums/NotificationDuration";
import InvestorLinkedPortfolioLookup from "../../../Models/Investors/InvestorLinkedPortfolioLookup";
import { AppService, Types } from "../../../Services/AppService";

@NeoModel
export default class InvestmentInfoVM extends Views.ViewModelBase {

    constructor(
        public portfolio: InvestorLinkedPortfolioLookup,
        public panelController: InfoPanelController,
        private apiClient = AppService.get(Types.ApiClients.PortfolioApiClient),
        private notificationService = AppService.get(Types.Neo.UI.GlobalNotifications)) {
        super();
    }

    public updateReInvestDividends() {
        this.taskRunner.run(async () => {
            await this.apiClient.reinvestDividends({portfolioTypeID: this.portfolio.portfolioTypeID, reinvestDividends: this.portfolio.pendingReinvestDividends});
            
            this.portfolio.reinvestDividends = this.portfolio.pendingReinvestDividends;

            this.notificationService.addSuccess(this.portfolio.portfolioType + " investment", "Dividend settings saved successfully.", NotificationDuration.Standard);
        });
    }
}