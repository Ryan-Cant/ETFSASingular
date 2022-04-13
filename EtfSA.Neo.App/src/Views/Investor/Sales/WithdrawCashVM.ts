import { List, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { injectable } from 'inversify';
import Instrument from '../../../Models/Base/Instrument';
import InvestorBankDetail from '../../../Models/Base/InvestorBankDetail';
import TradeCost, { TradeFees } from '../../../Models/Base/TradeCost';
import { Sale } from '../../../Models/Base/TradeRequest';
import { InvestableType } from '../../../Models/Enums/InvestableType';
import { NotificationDuration } from '../../../Models/Enums/NotificationDuration';
import { PortfolioBalance, PortfolioInstrumentBalance } from '../../../Models/Portfolio/PortfolioBalance';
import Investor from '../../../Models/Registration/Investor';
import Registration from '../../../Models/Registration/Registration';
import { AppService, Types } from '../../../Services/AppService';
import Home from '../../Dashboard/Dashboard';
import { OTPComponentVM } from '../../Registration/Components/OTPComponent';


@injectable()
@NeoModel
export default class WithdrawCashVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
        public appDataCache = AppService.get(Types.Services.AppDataCache),
        public currentInvestorService = AppService.get(Types.Services.CurrentInvestorService),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public instrumentApiClient = AppService.get(Types.ApiClients.InstrumentApiClient),
        private otpService = AppService.get(Types.Services.OtpService)
        ) {
        super(taskRunner);
    }

    public tradeCosts = new TradeCost();
    public instrumentBalanceInfo: PortfolioInstrumentBalance | null = null;
    public bankDetails = new InvestorBankDetail();
    public tradeFees = new TradeFees();
    public investor: Investor | null = null;
    public finalAmount: number = 0.00;
    public withdrawalAmount: number = 0.00;
    public instrumentCode: string = "";
    public isSubmitable: boolean = false;
    public bankDetailsModal: boolean = false;
    public withDrawAll: boolean = false;
    public cashBalanceAfter: number = 0.00;
    public currentInstrumentList = new List(Instrument);
    public currentInstrument : Instrument | null = null;
    public investableTypeID: number | null = 0.00;
    public hasTradeCosts: boolean = true;
    public currentSale: Sale | null = null;
    public showOtpPanel = false;
    private portfolioTypeID: number | null = 0;

    public async initialise() {
        this.tradeCosts = await this.taskRunner.waitFor(this.appDataCache.tradeCosts.getDataAsync());
        this.portfolioTypeID = this.currentInvestorService!.investorData!.accountInformationVM.appInvestorData.selectedPortfolio!.portfolioTypeID;

        const response = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(this.portfolioTypeID));
        this.currentInstrumentList.set(response.data);

        this.currentInstrument = this.currentInstrumentList.find(c => c.instrumentCode === this.instrumentCode) ?? null;
        this.hasTradeCosts = this.currentInstrument?.hasTradeCosts ?? true;

        if (!this.investor) {
            const investorResult = await this.taskRunner.waitFor(this.investorApiClient.getInvestor());
            this.investor = Investor.fromJSObject<Investor>(investorResult.data);
        }
    }

    public setPortfolioInstrumentBalance(portfolioInstrumentBalance: PortfolioInstrumentBalance | null){
        this.instrumentBalanceInfo = portfolioInstrumentBalance;
    }

    // public setInstrumentInfo(portfolioList: PortfolioBalance){
    //     this.instrumentBalanceInfo = portfolioList.instruments.find(c => c.instrumentCode === this.instrumentCode) ?? null;
    // }

    public checkValidations(minimumCheck: boolean = false) {
        this.isSubmitable =  true;

        if (minimumCheck){
            if (this.currentInstrument?.investableTypeID === InvestableType.Instrument) {
                this.isSubmitable = this.withdrawalAmount >= 300 ? true : false; 
                if (!this.isSubmitable) {
                    this.notifications.addWarning("Insufficient Amount", "Please enter at least R300.", NotificationDuration.Standard);
                }
            } else if (this.currentInstrument?.investableTypeID === InvestableType.ModelPortfolio) {
                this.isSubmitable = this.withdrawalAmount >= 1000 ? true : false; 
                if (!this.isSubmitable) {
                    this.notifications.addWarning("Insufficient Amount", "Please enter at least R1000.", NotificationDuration.Standard);
                }
            }
            if (this.withdrawalAmount < this.tradeFees.totalFees) {
                this.notifications.addWarning("Insufficient Amount", "Your sell instruction is lower than the total fees. Please enter a higher amount.", NotificationDuration.Standard);
                this.isSubmitable = false;
            } else {
                this.isSubmitable =  true;
            }
        }

        if (this.isSubmitable) {
            if ((Number(this.withdrawalAmount) + Number(this.tradeFees.totalFees)) <= this.instrumentBalanceInfo!.valueAvailable){
                this.isSubmitable =  true;
            } else  {
                this.notifications.addWarning("Insufficient Funds", "Your sell instruction plus the related costs exceed the amount in this account. Please enter a lower amount.", NotificationDuration.Standard);
                this.isSubmitable =  false;
            }
        }
    }

    public setTransactionFees(minimumCheck: boolean = false, maxWithdraw: boolean = false) {
        if (this.hasTradeCosts) {
            if (this.withdrawalAmount !== 0){
                if (maxWithdraw) {
                    this.tradeFees = this.tradeCosts.getFees(this.withdrawalAmount);
                    this.withdrawalAmount = this.withdrawalAmount - this.tradeFees.totalFees;
                }
                this.tradeFees = this.tradeCosts.getFees(this.withdrawalAmount);
                this.finalAmount = Number(this.withdrawalAmount) + Number(this.tradeFees.totalFees);
                this.checkValidations(minimumCheck)
            } else {
                this.setEmptyTransaction();
            }
        } else {
            this.finalAmount = this.withdrawalAmount;
            this.checkValidations(minimumCheck)
        }
    }

    public showBankDetails(){
        this.bankDetails = this.investor!.primaryBankDetails!;
        this.bankDetailsModal = true;
    }

    public BankDetailsConfirm(){
        // viewModel.currentInvestorService!.investorData!.accountInformationVM.beginEditBankDetails()
        // remember to set cashBalanceAfter when confirmed and back when not
    }

    public EditBankDetails(){
        this.bankDetailsModal = false;
        this.currentInvestorService!.investorData!.accountInformationVM.beginEditBankDetails();
        this.navigation.navigateToView(Home);
    }

    private setEmptyTransaction() {
        this.isSubmitable = false;
        this.tradeFees = new TradeFees();
        this.finalAmount = 0;
        this.withdrawalAmount = 0;
    }

    public WithdrawAvailableUnits(){
        this.withdrawalAmount = this.instrumentBalanceInfo!.valueAvailable;
        this.setTransactionFees(true, true);
        this.withDrawAll = this.withDrawAll ? false : true;
    }

    public PaymentType(){
        // set debit day
        // set payment type
    }

    public setSaleInformation(otpEntered: string) {
        if (this.currentInstrument !== null || this.isSubmitable == true || this.portfolioTypeID !== null) {
            this.currentSale = new Sale();
            this.currentSale.amount = this.finalAmount;
            this.currentSale.instrumentID = this.currentInstrument?.instrumentID ?? 0;
            this.currentSale.otp = otpEntered;
            this.currentSale.portfolioTypeID = this.portfolioTypeID ?? 0;
        } else {
            this.setEmptyTransaction();
            this.showOtpPanel = false;
            this.notifications.addWarning("Issue during submition of sale", "Please try again", NotificationDuration.Standard);
        }
    }

    public SendOtp() {
        this.showOtpPanel = true;
        this.otpService.sendOtp();
    }
}