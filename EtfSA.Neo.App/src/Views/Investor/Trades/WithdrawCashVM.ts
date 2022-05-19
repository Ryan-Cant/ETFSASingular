import { List, Misc, ModalUtils, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AxiosError } from "axios";
import { injectable } from 'inversify';
import APIResponse from '../../../Models/APIResponse';
import APIValidationMessage from "../../../Models/APIValidationMessage";
import InvestorBankDetail from '../../../Models/Base/InvestorBankDetail';
import { TradeFees } from '../../../Models/Base/TradeCost';
import { Sale } from '../../../Models/Base/TradeRequest';
import { NotificationDuration } from '../../../Models/Enums/NotificationDuration';
import { PortfolioInstrumentBalance } from '../../../Models/Portfolio/PortfolioBalance';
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
        public otpService = AppService.get(Types.Services.OtpService),
        private tradeRequestApiClient = AppService.get(Types.ApiClients.TradeRequestApiClient),
        private appDataCache = AppService.get(Types.Services.AppDataCache),
        private currentInvestorService = AppService.get(Types.Services.CurrentInvestorService),
        private investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient)
        ) {
        super(taskRunner);
    }

    public currentSale = new Sale();
    public instrumentBalanceDetails: PortfolioInstrumentBalance | null = null;
    public investor: Investor | null = null;
    public bankDetails: InvestorBankDetail | null = null;
    private portfolioTypeID: number | null = 0;
    public isWithdrawAll: boolean = false;
    public showSuccessModal: boolean = false;

    public async initialise() {
        this.currentSale.tradeCosts = await this.taskRunner.waitFor(this.appDataCache.tradeCosts.getDataAsync());
        this.currentSale.valueAvailable = this.instrumentBalanceDetails!.valueAvailable;
        this.portfolioTypeID = this.currentInvestorService!.investorData!.selectedPortfolio!.portfolioTypeID;

        if (!this.investor) {
            const investorResult = await this.taskRunner.waitFor(this.investorApiClient.getInvestor());
            this.investor = Investor.fromJSObject<Investor>(investorResult.data);
            if (!this.investor) {
                this.notifications.addDanger("Error loading investor", "An error occured when opening the withdrawal page. Please contact ETFSA by email using hub@etfsa.co.za.", NotificationDuration.Long);
                this.navigateToDashboard();
            }
        }
    }

    public setPortfolioInstrumentBalance(portfolioInstrumentBalance: PortfolioInstrumentBalance | null){
        if (portfolioInstrumentBalance === null) {
            this.notifications.addDanger("Error loading portfolio", "An error occured when opening the withdrawal page. Please contact ETFSA by email using hub@etfsa.co.za.", NotificationDuration.Long);
            this.navigateToDashboard();
        } else {
            this.instrumentBalanceDetails = portfolioInstrumentBalance;
        }
    }

    public setTransactionFees() {
        if (this.instrumentBalanceDetails!.hasTradeCosts) {
            if (this.currentSale.amount !== 0) {
                this.currentSale.tradeFees = this.currentSale.tradeCosts.getFees(this.currentSale.amount);
            } else {
                this.setEmptyTransaction();
            }
        }    
    }

    public setBankDetails(){
        this.bankDetails = this.investor!.primaryBankDetails!;
    }

    public editBankDetails(){
        this.bankDetails = null;
        this.currentInvestorService!.investorData!.accountInformationVM.beginEditBankDetails();
        this.navigateToDashboard();
    }

    private setEmptyTransaction() {
        this.currentSale.tradeFees = new TradeFees();
        this.currentSale.amount = 0;
    }

    public withdrawAvailableUnits(){
        this.currentSale.amount = this.currentSale.valueAvailable;
        this.setTransactionFees();
        if (this.isWithdrawAll) {
            this.currentSale.amount = 0;
            this.setEmptyTransaction();
        }
        this.isWithdrawAll = this.isWithdrawAll ? false : true;
    }

    public async SubmitSale() {
        if (this.instrumentBalanceDetails !== null && this.portfolioTypeID !== null) {
            try {
                // Populate sell instruction
                this.currentSale.instrumentID = this.instrumentBalanceDetails.instrumentID;
                this.currentSale.portfolioTypeID = this.portfolioTypeID!;

                // Check OTP then submit sell instruction
                const newSellInstruction = this.currentSale.toJSObject();
                await this.taskRunner.run(async () => {
                    var sellRequest = await this.tradeRequestApiClient.sale(newSellInstruction);
                    APIResponse.fromJSObject<APIResponse>(sellRequest.data);
                    this.otpService.currentModel = null;
                    this.showSuccessModal = true;
                });
            }
            catch (e) {
                if ((e as AxiosError).isAxiosError) {
                    const axiosError = e as AxiosError;
                    const errors = axiosError.response!.data.apiValidationMessageList as List<APIValidationMessage>;
                    var isOtpError: boolean = false;

                    errors.forEach(error => {
                        var errorDetail = error.detail.toLocaleLowerCase();
                        if (errorDetail.includes("otp")) {
                            if (errorDetail.includes("locked out")) {
                                this.otpService.currentModel = null;
                                this.navigateToDashboard();
                            } else {
                                this.showOtp(false);
                            }
                            isOtpError = true;
                        }
                    });

                    if (!isOtpError) {
                        this.notifications.addWarning("OTP", "An issue occurred during the submission of your OTP, please try again or contact ETFSA by email using hub@etfsa.co.za.", NotificationDuration.Long);
                    }
                }
            }
        } else {
            this.setEmptyTransaction();
            this.notifications.addWarning("Issue during submition of sale", "Please try again", NotificationDuration.Long);
        }
    }

    public async sendOtp(sendOtp: boolean = true) {
        this.bankDetails = null;
        const result = await this.otpService.showOtpModal(this.investor!, sendOtp);

        if (result.otp) {
            this.currentSale.otp = result.otp;
            await this.SubmitSale();
        }
        return result;
    }

    public async showOtp(resendOtp: boolean = true) {
        const result = await this.sendOtp(resendOtp);
        if (result.cancelled) {
            if ((await ModalUtils.showYesNo("Cancel Withdrawal", "Are you sure you want to cancel the withdrawal?")) === Misc.ModalResult.No) {
                this.showOtp(false);
            } else {
                this.otpService.currentModel = null;
            }
        }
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