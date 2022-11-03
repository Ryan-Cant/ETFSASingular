import { List, Misc, ModalUtils, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import Instrument from "../../../Models/instrument/Instrument";
import InvestorOTPDetails from "../../../Models/Base/InvestorOTPDetails";
import { TradeFees } from "../../../Models/Base/TradeCost";
import { TradeRequest } from "../../../Models/Base/TradeRequest";
import { NotificationDuration } from "../../../Models/Enums/NotificationDuration";
import { PortfolioInstrumentBalance } from "../../../Models/Portfolio/PortfolioBalance";
import Investor from "../../../Models/Registration/Investor";
import { AppService, Types } from '../../../Services/AppService';
import StringConstants from "../../../Services/StringConstants";
import Home from '../../Dashboard/Dashboard';
import { InstrumentDetail } from '../../../Models/instrument/InstrumentDetail';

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

    public tradeRequest = new TradeRequest();
    public investor: Investor | null = null;
    public investorOTPDetails: InvestorOTPDetails | null = null;
    public showSuccessModal: boolean = false;
    public isPercentage: boolean = true;
    public instruments = new List(Instrument);
    public hasTradeCosts: boolean = true;
    public hasTradeCostsList: boolean[] = [];

    get availableInstruments() {
        return this.instruments.filter(i => i.instrumentID !== this.tradeRequest.switchFromInstrumentID && !this.tradeRequest.selectedInstruments.find(c => c.instrumentID === i.instrumentID));
    }

    public async load(portfolioInstrumentBalance: PortfolioInstrumentBalance | null) {
        if (portfolioInstrumentBalance !== null) {
            this.initialiseTradeRequest(portfolioInstrumentBalance)
            var instrumentResult = await this.taskRunner.waitFor(this.instrumentApiClient.getTradeableInstrumentList(this.tradeRequest.portfolioTypeID));
            this.instruments.set(instrumentResult.data);

            if (!this.investor) {
                const investorResult = await this.taskRunner.waitFor(this.investorApiClient.getInvestorOTPDetails());
                this.investorOTPDetails = InvestorOTPDetails.fromJSObject<InvestorOTPDetails>(investorResult.data);
                
                if (!this.investorOTPDetails) {
                    this.notifications.addDanger("Error loading investor", StringConstants.getErrorNotificationText("while opening the switch page"), NotificationDuration.Long);
                    this.navigateToDashboard();
                }
            }
        } else {
            this.notifications.addDanger("Error loading portfolio", StringConstants.getErrorNotificationText("while opening the switch page"), NotificationDuration.Long);
            this.navigateToDashboard();
        }
    }

    public calculateTradeFees() {
        if (this.tradeRequest.selectedInstruments.length > 0) {
            this.tradeRequest.selectedInstruments.forEach(si => this.instruments.find(i => i.instrumentID === si.instrumentID && si.setTradeValues(this.tradeRequest, i, true)));
        } else {
            this.tradeRequest = new TradeRequest();
        }
    }
    
    public switchPreferredProportions() {
        this.isPercentage = !this.isPercentage;
    }

    public async sendOtp(sendOtp: boolean = true) {
        const result = await this.otpService.showOtpModal(this.investorOTPDetails!, sendOtp);

        if (result.otp) {
            this.tradeRequest.otp = result.otp;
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

    private async SubmitSwitch() {
        if (this.tradeRequest.portfolioTypeID !== null) {
            const newSwitchInstruction = this.tradeRequest.toJSObject();
            await this.taskRunner.run(async (options) => {
                options.onError = (e) => {
                    if (!e.isServerError) {
                        var errorDetail = e.body.toLocaleLowerCase();
                        if (errorDetail.includes("otp")) {
                            if (errorDetail.includes("locked out")) {
                                this.otpService.currentModel = null;
                                this.navigateToDashboard();
                            } else {
                                this.showOtp(false);
                            }
                        };
                    } else {
                        this.notifications.addWarning("OTP", StringConstants.getErrorNotificationText("during the submission of your OTP"), NotificationDuration.Long);
                    }
                }
                await this.tradeRequestApiClient.switch(newSwitchInstruction);
                this.otpService.currentModel = null;
                this.showSuccessModal = true;
            })
        } else {
            this.tradeRequest = new TradeRequest()
            this.notifications.addWarning("Encountered an issue during submission", "Please try again", NotificationDuration.Long);
        }
    }

    private async initialiseTradeRequest( portfolioInstrumentBalance: PortfolioInstrumentBalance) {
        this.tradeRequest.tradeCosts = await this.taskRunner.waitFor(this.appDataCache.tradeCosts.getDataAsync())
        this.tradeRequest.valueAvailable = portfolioInstrumentBalance.valueAvailable;
        this.tradeRequest.switchFromInstrumentID = portfolioInstrumentBalance.instrumentID;
        this.tradeRequest.instrumentName = portfolioInstrumentBalance.instrument;
        this.tradeRequest.portfolioTypeID = this.currentInvestorService.investorData!.selectedPortfolio!.portfolioTypeID;
        this.hasTradeCosts = portfolioInstrumentBalance.hasTradeCosts;
        this.tradeRequest.selectedInstruments.addNew();
    }

    public checkInstrumentInd(currentInstrumentDetail: InstrumentDetail, isDisabled: boolean) {
        return isDisabled || (currentInstrumentDetail.instrumentID === null);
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