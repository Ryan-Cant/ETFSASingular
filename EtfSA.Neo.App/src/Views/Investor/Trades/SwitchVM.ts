import { List, Misc, ModalUtils, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AxiosError } from "axios";
import APIResponse from "../../../Models/APIResponse";
import APIValidationMessage from "../../../Models/APIValidationMessage";
import { InvestableType } from "../../../Models/Base/Enums/InvestableType";
import Instrument from "../../../Models/Base/Instrument";
import { TradeFees } from "../../../Models/Base/TradeCost";
import { InstrumentsToDetails, Switch } from "../../../Models/Base/TradeRequest";
import { NotificationDuration } from "../../../Models/Enums/NotificationDuration";
import { PortfolioInstrumentBalance } from "../../../Models/Portfolio/PortfolioBalance";
import Investor from "../../../Models/Registration/Investor";
import { AppService, Types } from '../../../Services/AppService';
import Home from '../../Dashboard/Dashboard';

@NeoModel
export default class SwitchVM extends Views.ViewModelBase {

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

    public currentSwitch = new Switch();
    public instrumentBalanceDetails: PortfolioInstrumentBalance | null = null;
    public investor: Investor | null = null;
    public showSuccessModal: boolean = false;
    public isPercentage: boolean = true;
    public toInstruments = new List(Instrument);
    public totalPercentage: number = 0;
    public displayTradeCost: boolean = false;

    public async initialise() {
        this.currentSwitch.tradeCosts = await this.taskRunner.waitFor(this.appDataCache.tradeCosts.getDataAsync());
        this.currentSwitch.valueAvailable = this.instrumentBalanceDetails!.valueAvailable;
        this.currentSwitch.instrumentID_From = this.instrumentBalanceDetails!.instrumentID;
        this.currentSwitch.portfolioTypeID = this.currentInvestorService!.investorData!.selectedPortfolio!.portfolioTypeID;
        this.currentSwitch.InstrumentsToDetails.addNew();
        this.displayTradeCost = this.instrumentBalanceDetails!.hasTradeCosts;

        var instrumentResult = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(this.currentSwitch.portfolioTypeID));
        this.toInstruments.set(instrumentResult.data);

        var switchInstrument = this.toInstruments.find(c => c.instrumentID === this.currentSwitch.instrumentID_From)

        // Remove Instrument_From from the available switch instruments
        if (switchInstrument) {
            this.toInstruments.remove(switchInstrument)
        } else {
            this.notifications.addDanger("Error loading instrument", "An error occured while loading this instrument. Please try again or contact ETFSA by email using hub@etfsa.co.za.", NotificationDuration.Long);
            this.navigateToDashboard();
        }

        if (!this.investor) {
            const investorResult = await this.taskRunner.waitFor(this.investorApiClient.getInvestor());
            this.investor = Investor.fromJSObject<Investor>(investorResult.data);
            if (!this.investor) {
                this.notifications.addDanger("Error loading investor", "An error occured when opening the switch page. Please contact ETFSA by email using hub@etfsa.co.za.", NotificationDuration.Long);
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

    public recalculateSwitch(currentInstrumentDetail: InstrumentsToDetails) {

        // Setting the rand amount before starting on the calculations
        if (!this.isPercentage) {
            currentInstrumentDetail.amount = this.currentSwitch.valueAvailable * currentInstrumentDetail.percentage;
        } else {
            currentInstrumentDetail.percentage = currentInstrumentDetail.amount / this.currentSwitch.valueAvailable;
        }
        
        this.totalPercentage = 0;
        this.currentSwitch.amount = 0;

        // Setting the switch totals before doing the calculations
        this.currentSwitch.InstrumentsToDetails.forEach(c => {
            this.currentSwitch.amount = this.currentSwitch.amount + c.amount;
            this.totalPercentage = this.totalPercentage + c.percentage;
        })
        this.currentSwitch.amount = Math.trunc(this.currentSwitch.amount * 100) / 100

        if (this.currentSwitch.InstrumentsToDetails.length > 0) {
            
            this.currentSwitch.InstrumentsToDetails.forEach(instrumentDetail => {

                var currentInstrument = new Instrument();
                currentInstrument = this.toInstruments.find(i => i.instrumentID === instrumentDetail.instrumentID_To) ?? new Instrument();
                this.displayTradeCost = !this.instrumentBalanceDetails!.hasTradeCosts ? (currentInstrument.hasTradeCosts ? true : this.displayTradeCost) : this.displayTradeCost

                if (currentInstrument.instrumentID !== 0) {
                    instrumentDetail.amount = Math.round(instrumentDetail.amount * 100) / 100;

                    var sellAmountFees = this.currentSwitch.tradeCosts.getFees(this.currentSwitch.amount).totalFees;
                    var sellAmountMinusFees = this.currentSwitch.amount - sellAmountFees;

                    // Set minimum values for validations
                    if (currentInstrument.investableTypeID === InvestableType.Instrument) {

                        instrumentDetail.minimumRandValue = this.currentSwitch.tradeCosts.instrumentMinimumTradeValue;
                    } else {
                        instrumentDetail.minimumRandValue = this.currentSwitch.tradeCosts.modelPortfolioMinimumTradeValue;
                        // Model portfolios won't have a buy price, thus the estimated units shouldn't be validated
                        instrumentDetail.minimumEstimatedUnits = 0;
                    }
                    instrumentDetail.minimumRandValue = instrumentDetail.minimumRandValue > currentInstrument.buyPrice ? instrumentDetail.minimumRandValue : currentInstrument.buyPrice;
                    instrumentDetail.minimumPercentageValue = instrumentDetail.minimumRandValue / this.currentSwitch.valueAvailable;

                    // Set estimated units and trade fees
                    if (instrumentDetail.amount > 0) {
                        instrumentDetail.tradeFees = currentInstrument.hasTradeCosts ? this.currentSwitch.tradeCosts.getFees(instrumentDetail.amount) : new TradeFees();
                        this.currentSwitch.tradeFees = this.instrumentBalanceDetails!.hasTradeCosts ? this.currentSwitch.tradeCosts.getFees(this.currentSwitch.amount) : new TradeFees();
                        var estimatedUnitsCalculation = ((sellAmountMinusFees * instrumentDetail.amount / this.currentSwitch.amount) - instrumentDetail.tradeFees.totalFees) / currentInstrument.buyPrice;
                        instrumentDetail.estimatedUnits = currentInstrument.buyPrice > 0 ? Math.floor(estimatedUnitsCalculation) : 0;
                        this.setTradeFees();
                    }
                }
            });
        } else {
            this.setEmptySwitch();
        }
    }

    public checkInstrument(currentInstrumentDetail: InstrumentsToDetails) {
        
        // Checking if the instrument added is not already in the list of switch instruments
        if (currentInstrumentDetail.instrumentID_To !== null && currentInstrumentDetail.instrumentID_To !== 0) {
            var duplicateCount = this.currentSwitch.InstrumentsToDetails.filter(c => c.instrumentID_To === currentInstrumentDetail.instrumentID_To).length
            if (duplicateCount > 1) {
                this.notifications.addDanger("Error loading instrument", "This instrument has already been chosen. Please choose another instrument.", NotificationDuration.Long);
                this.currentSwitch.InstrumentsToDetails.remove(currentInstrumentDetail);
            }
            this.recalculateSwitch(currentInstrumentDetail);
        } else {
            currentInstrumentDetail.estimatedUnits = 0;
            currentInstrumentDetail.amount = 0;
            currentInstrumentDetail.percentage = 0;
            currentInstrumentDetail.tradeFees = new TradeFees();
            this.recalculateSwitch(currentInstrumentDetail);
        }
    }

    public setTradeFees() {
        var totalInstrumentToTradeFees = new TradeFees();

        // Calculate fees for each instrument to
        this.currentSwitch.InstrumentsToDetails.forEach(e => {
            totalInstrumentToTradeFees.brokerage = totalInstrumentToTradeFees.brokerage + e.tradeFees.brokerage;
            totalInstrumentToTradeFees.vat = totalInstrumentToTradeFees.vat + e.tradeFees.vat;
            totalInstrumentToTradeFees.strateFee = totalInstrumentToTradeFees.strateFee + e.tradeFees.strateFee;
        });

        // Calculate fees for the instrument from
        this.currentSwitch.tradeFees.brokerage = this.currentSwitch.tradeFees.brokerage + totalInstrumentToTradeFees.brokerage;
        this.currentSwitch.tradeFees.vat = this.currentSwitch.tradeFees.vat + totalInstrumentToTradeFees.vat;
        this.currentSwitch.tradeFees.strateFee = this.currentSwitch.tradeFees.strateFee + totalInstrumentToTradeFees.strateFee;
    }

    public checkInstrumentInd(currentInstrumentDetail: InstrumentsToDetails, isPercentage: boolean) {
        return isPercentage || (currentInstrumentDetail.instrumentID_To === undefined || currentInstrumentDetail.instrumentID_To === 0);
    }

    public switchPreferedProportions() {
        this.isPercentage = this.isPercentage ? false : true;
    }

    public async sendOtp(sendOtp: boolean = true) {
        const result = await this.otpService.showOtpModal(this.investor!, sendOtp);

        if (result.otp) {
            this.currentSwitch.otp = result.otp;
            await this.SubmitSwitch();
        }
        return result;
    }

    public async showOtp(resendOtp: boolean = true) {
        const result = await this.sendOtp(resendOtp);
        if (result.cancelled) {
            if ((await ModalUtils.showYesNo("Cancel Switch", "Are you sure you want to cancel the switch?")) === Misc.ModalResult.No) {
                this.showOtp(false);
            } else {
                this.otpService.currentModel = null;
            }
        }
    }

    public async SubmitSwitch() {
        if (this.instrumentBalanceDetails !== null && this.currentSwitch.portfolioTypeID !== null) {
            try {
                // Check OTP then submit switch instruction
                this.currentSwitch.amount = Math.round(this.currentSwitch.amount * 100) / 100;
                const newSwitchInstruction = this.currentSwitch.toJSObject();
                await this.taskRunner.run(async () => {
                    var switchRequest = await this.tradeRequestApiClient.switch(newSwitchInstruction);
                    APIResponse.fromJSObject<APIResponse>(switchRequest.data);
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
            this.setEmptySwitch();
            this.notifications.addWarning("Issue during submition of switch", "Please try again", NotificationDuration.Long);
        }
    }

    public setEmptySwitch() {
        this.currentSwitch.InstrumentsToDetails = new List(InstrumentsToDetails);
        this.currentSwitch.tradeFees = new TradeFees(); 
        this.currentSwitch.amount = 0;
        this.currentSwitch.InstrumentsToDetails.addNew();
        this.displayTradeCost = this.instrumentBalanceDetails!.hasTradeCosts;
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