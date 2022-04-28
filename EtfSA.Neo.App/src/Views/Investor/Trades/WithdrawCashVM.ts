import { List, Misc, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { injectable } from 'inversify';
import APIResponse from '../../../Models/APIResponse';
import Instrument from '../../../Models/Base/Instrument';
import InvestorBankDetail from '../../../Models/Base/InvestorBankDetail';
import { TradeFees } from '../../../Models/Base/TradeCost';
import { Sale } from '../../../Models/Base/TradeRequest';
import { NotificationDuration } from '../../../Models/Enums/NotificationDuration';
import { PortfolioInstrumentBalance } from '../../../Models/Portfolio/PortfolioBalance';
import { OtpType } from '../../../Models/Registration/Enums/OtpType';
import Investor from '../../../Models/Registration/Investor';
import { AppService, Types } from '../../../Services/AppService';
import Home from '../../Dashboard/Dashboard';

@injectable()
@NeoModel
export default class WithdrawCashVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
        private otpService = AppService.get(Types.Services.OtpService),
        private tradeRequestApiClient = AppService.get(Types.ApiClients.TradeRequestApiClient),
        private appDataCache = AppService.get(Types.Services.AppDataCache),
        private currentInvestorService = AppService.get(Types.Services.CurrentInvestorService),
        private investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        private instrumentApiClient = AppService.get(Types.ApiClients.InstrumentApiClient)
        ) {
        super(taskRunner);
    }

    public currentSale = new Sale();
    public currentInstrument : Instrument | null = null;
    private portfolioTypeID: number | null = 0;
    public bankDetails = new InvestorBankDetail();
    public instrumentBalanceDetails: PortfolioInstrumentBalance | null = null;
    public investor: Investor | null = null;
    public instrumentCode: string = "";
    public isSubmitable: boolean = false;
    public isWithdrawAll: boolean = false;
    public isEmail: boolean = false;
    public showOtpModal: boolean = false;
    public showSuccessModal: boolean = false;
    public showBankDetailsModal: boolean = false;

    public async initialise() {
        this.currentSale.tradeCosts = await this.taskRunner.waitFor(this.appDataCache.tradeCosts.getDataAsync());
        this.currentSale.valueAvailable = this.instrumentBalanceDetails!.valueAvailable;
        this.portfolioTypeID = this.currentInvestorService!.investorData!.selectedPortfolio!.portfolioTypeID;

        var currentInstrumentList = new List(Instrument); 
        const response = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(this.portfolioTypeID));
        currentInstrumentList.set(response.data);

        var errorMessage = "";
        this.currentInstrument = currentInstrumentList.find(c => c.instrumentCode === this.instrumentCode) ?? null;
        errorMessage = this.currentInstrument === null ? "The instrument is not avalailable, try again or contact ETFSA by email using hub@etfsa.co.za." : errorMessage;

        if (!this.investor) {
            const investorResult = await this.taskRunner.waitFor(this.investorApiClient.getInvestor());
            this.investor = Investor.fromJSObject<Investor>(investorResult.data);
            errorMessage = this.investor == null ? "There was a issue with your investment details. Please contact ETFSA by email using hub@etfsa.co.za." : errorMessage;
        }

        if (errorMessage !== "") {
            this.displayErrorMessage("Error loading withdraw", errorMessage);
        }
    }

    public setPortfolioInstrumentBalance(portfolioInstrumentBalance: PortfolioInstrumentBalance | null){
        if (portfolioInstrumentBalance === null) {
            this.displayErrorMessage("Error loading withdraw", "An error occured when opening the withdraw. Please contact ETFSA by email using hub@etfsa.co.za.");
        } else {
            this.instrumentBalanceDetails = portfolioInstrumentBalance;
        }
    }

    public checkSubmitStatus() {
        this.isSubmitable =  true;

        if ((this.currentSale.amount <= this.currentSale.tradeFees.totalFees)) {
            this.isSubmitable = false;
        } else {
            this.isSubmitable =  true;
        }

        if (this.isSubmitable && !this.isWithdrawAll) {
            if (Number(this.currentSale.amount) <= this.currentSale.valueAvailable){
                this.isSubmitable =  true;
            } else  {
                this.isSubmitable =  false;
            }
        }
    }

    public setTransactionFees(maxWithdraw: boolean = false) {
        if (this.currentInstrument?.hasTradeCosts) {
            if (this.currentSale.amount !== 0){
                this.currentSale.tradeFees = this.currentSale.tradeCosts.getFees(this.currentSale.amount);
                this.checkSubmitStatus()
            } else {
                this.setEmptyTransaction();
            }
        } else {
            this.currentSale.amount = this.currentSale.amount;
            this.checkSubmitStatus()
        }     
    }

    public showBankDetails(){
        this.bankDetails = this.investor!.primaryBankDetails!;
        this.showBankDetailsModal = true;
    }

    public editBankDetails(){
        this.showBankDetailsModal = false;
        this.currentInvestorService!.investorData!.accountInformationVM.beginEditBankDetails();
        this.navigateToDashboard();
    }

    private setEmptyTransaction() {
        this.isSubmitable = false;
        this.currentSale.tradeFees = new TradeFees();
        this.currentSale.amount = 0;
    }

    public withdrawAvailableUnits(){
        this.currentSale.amount = this.currentSale.valueAvailable;
        this.setTransactionFees(true);
        if (this.isWithdrawAll) {
            this.currentSale.amount = 0;
            this.setEmptyTransaction();
        }
        this.isWithdrawAll = this.isWithdrawAll ? false : true;
    }

    public async setSaleInformation() {
        if (this.currentInstrument !== null && this.isSubmitable === true && this.portfolioTypeID !== null) {

            // Populate sell instruction
            this.currentSale.instrumentID = this.currentInstrument!.instrumentID;
            this.currentSale.portfolioTypeID = this.portfolioTypeID!;

            // Check OTP then submit sell instruction
            const newSellInstruction = this.currentSale.toJSObject();
                await this.taskRunner.run(async (options) => {
                options.errorHandling = Misc.ErrorDisplayType.ShowModal;
                var sellRequest = await this.tradeRequestApiClient.sale(newSellInstruction);
                APIResponse.fromJSObject<APIResponse>(sellRequest.data);
                this.showOtpModal = false;
                this.showSuccessModal = true;
            });

        } else {
            this.setEmptyTransaction();
            this.showOtpModal = false;
            this.notifications.addWarning("Issue during submition of sale", "Please try again", NotificationDuration.Long);
        }
    }

    public sendOtp(resend: boolean = false) {
        this.showBankDetailsModal = false;
        this.showOtpModal = true;
        this.otpService.sendOtp();
        if (resend) {
            if (this.investor!.otpMethod === OtpType.Email) {
                this.notifications.addPrimary("New OTP Sent", `A new OTP has been sent to your email address (${this.investor!.emailAddress})`, NotificationDuration.Long)
                this.isEmail = true;
            } else {
                this.notifications.addPrimary("New OTP Sent", `A new OTP has been sent to your cellphone (${this.investor!.cellNo})`, NotificationDuration.Long)
                this.isEmail = false;
            }
        }
    }

    private displayErrorMessage(errorTitle: string, errorMessage: string) {
        this.notifications.addDanger(errorTitle, errorMessage, NotificationDuration.Long);
        this.navigateToDashboard();
    }
     
    public navigateToDashboard(success: boolean = false) {
        if (success) {
            this.currentInvestorService.portfolioData!.resetPortfolioData();
            this.navigation.navigateToView(Home);
        } else {
            this.navigation.navigateToView(Home);
        }
    }
}