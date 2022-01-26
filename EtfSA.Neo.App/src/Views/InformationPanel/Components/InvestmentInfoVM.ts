import { NeoModel } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import { InfoPanelController } from "../../../App/Components/InfoPanel";
import { RecurringTradeRequest, RecurringTradeRequestPost } from "../../../Models/Base/RecurringTradeRequest";
import { NotificationDuration } from "../../../Models/Enums/NotificationDuration";
import InvestorLinkedPortfolioLookup from "../../../Models/Investors/InvestorLinkedPortfolioLookup";
import { AppService, Types } from "../../../Services/AppService";

@NeoModel
export default class InvestmentInfoVM extends Views.ViewModelBase {

    constructor(
        public portfolio: InvestorLinkedPortfolioLookup,
        public panelController: InfoPanelController,
        private apiClient = AppService.get(Types.ApiClients.PortfolioApiClient),
        private notificationService = AppService.get(Types.Neo.UI.GlobalNotifications),
        private debitOrderApiClient = AppService.get(Types.ApiClients.RecurringTradeRequestApiClient),
        public appDataCache = AppService.get(Types.Services.AppDataCache),
        private otpService = AppService.get(Types.Services.OtpService)) {
        super();
    }

    public updateReInvestDividends() {
        this.taskRunner.run(async () => {
            await this.apiClient.reinvestDividends({portfolioTypeID: this.portfolio.portfolioTypeID, reinvestDividends: this.portfolio.pendingReinvestDividends});
            
            this.portfolio.reinvestDividends = this.portfolio.pendingReinvestDividends;

            this.notificationService.addSuccess(this.portfolio.portfolioType + " investment", "Dividend settings saved successfully.", NotificationDuration.Standard);
        });
    }

    // Debit orders.

    public debitOrderDetails: InvestorLinkedPortfolioLookup | null = null;
    public editingDebitOrder: RecurringTradeRequestPost | null = null;

    public async manageDebitOrders() {
        this.panelController.forward("DebitOrders");

        const debitOrderDetails = this.portfolio.clone();
        if (this.portfolio.debitOrderAmount !== null) {
            const result = await this.taskRunner.waitFor(this.debitOrderApiClient.getRecurringTradeRequestList(this.portfolio.portfolioTypeID));

            debitOrderDetails.debitOrderList.set(result.data);
        }
        this.debitOrderDetails = debitOrderDetails;
    }

    public changeDebitOrderDay(day: number) {

        this.taskRunner.run(async () => {
            await this.debitOrderApiClient.postRecurringTradeRequest({ portfolioTypeID: this.portfolio.portfolioTypeID, debitOrderDay: day});

            // Update previously loaded data.
            this.portfolio.debitOrderDay = day;
            this.notificationService.addSuccess(this.portfolio.portfolioType + " investment", "Debit order date updated successfully.", NotificationDuration.Standard);
        })
    }

    public async editDebitOrder(debitOrder: RecurringTradeRequest) {
        this.editingDebitOrder = RecurringTradeRequestPost.mapFrom<RecurringTradeRequestPost>(debitOrder);
        this.editingDebitOrder.tradeCosts = await this.appDataCache.tradeCosts.fetchInitial();

        this.panelController.forward("EditDebitOrder");
    }

    public async confirmChangeDebitOrder() {
        if (this.editingDebitOrder) {
            const prevOtp = await this.taskRunner.waitFor(this.otpService.sendOtp());
            if (prevOtp) {
                this.editingDebitOrder.otp = prevOtp;
                this.submitChangeDebitOrder();
            } else {
                this.editingDebitOrder.hasSentOtp = true;
            }
        }
    }

    public submitChangeDebitOrder() {
        this.taskRunner.run(async () => {
            if (this.editingDebitOrder) {
                await this.debitOrderApiClient.postRecurringTradeRequest(this.editingDebitOrder.toJSObject());
                this.otpService.storeValidOtp(this.editingDebitOrder.otp);
    
                // Update previously loaded data.
                const debitOrder = this.debitOrderDetails!.debitOrderList.find(c => c.instrumentID === this.editingDebitOrder!.instrumentID)!;
                debitOrder.amount = this.editingDebitOrder!.amount;
                this.portfolio.debitOrderAmount = this.debitOrderDetails!.totalDebitOrderAmount;
    
                this.notificationService.addSuccess(this.portfolio.portfolioType + " investment", "Debit order updated successfully.", NotificationDuration.Standard);
                this.panelController.back();
            }
        });
    }

    public cancelDebitOrder(debitOrder: RecurringTradeRequest) {

        this.taskRunner.run(async () => {

            await this.debitOrderApiClient.cancelRecurringTradeRequest({ portfolioTypeID: debitOrder.portfolioTypeID, instrumentID: debitOrder.instrumentID });
            this.debitOrderDetails!.debitOrderList.remove(debitOrder);
            this.portfolio.debitOrderAmount = this.debitOrderDetails!.totalDebitOrderAmount;

            this.notificationService.addSuccess(this.portfolio.portfolioType + " investment", "Debit order cancelled successfully.", NotificationDuration.Standard);
        });
    }
}