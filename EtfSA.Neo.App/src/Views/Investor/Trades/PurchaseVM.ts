import { List, Misc, ModalUtils } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import Instrument from "../../../Models/Base/Instrument";
import { InstrumentsToDetails } from "../../../Models/Base/InstrumentsToDetails";
import InvestorOTPDetails from "../../../Models/Base/InvestorOTPDetails";
import { Purchase } from "../../../Models/Base/TradeRequest";
import { NotificationDuration } from "../../../Models/Enums/NotificationDuration";
import Investor from "../../../Models/Registration/Investor";
import { AppService, Types } from '../../../Services/AppService';
import StringConstants from "../../../Services/StringConstants";
import ProductView from "./Product";
import Dashboard from '../../Dashboard/Dashboard';


export default class PurchaseVM extends Views.ViewModelBase {

  constructor(
    taskRunner = AppService.get(Types.Neo.TaskRunner),
    private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    private otpService = AppService.get(Types.Services.OtpService),
    private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    private currentInvestorService = AppService.get(Types.Services.CurrentInvestorService),
    private appDataCache = AppService.get(Types.Services.AppDataCache),
    // private tradeRequestApiClient = AppService.get(Types.ApiClients.TradeRequestApiClient),

  ) {
    super(taskRunner);
  }

  public purchase = new Purchase();
  public investorOTPDetails: InvestorOTPDetails | null = null;
  public investor: Investor | null = null;
  public instruments = new List(Instrument);
  public showSuccessModal: boolean = false; 

  public get availableInstruments() {
    return this.instruments//.filter(i => i.instrumentID !== -1 && !this.purchase.selectedInstruments.find(c => c.instrumentID_To === i.instrumentID))
  }

  public async load(instrument: Instrument) {
    this.purchase.portfolioTypeID = this.currentInvestorService.investorData!.selectedPortfolio!.portfolioTypeID;
    let preloadedInstrument = new InstrumentsToDetails()
    preloadedInstrument.instrumentID_To = instrument.instrumentID

    this.purchase.selectedInstruments.push(preloadedInstrument)
    this.purchase.tradeCosts = await this.taskRunner.waitFor(this.appDataCache.tradeCosts.getDataAsync());
  }

  public async showOtp(resendOtp: boolean = true) {
    const result = await this.sendOtp(resendOtp);

    if (result.cancelled) {
      if ((await ModalUtils.showYesNo("Cancel Purchase", "Are you sure you want to cancel this transaction?")) === Misc.ModalResult.No) {
        this.showOtp(false);
      } else {
        this.otpService.currentModel = null;
      }
    }
  }

  public async sendOtp(sendOtp: boolean = true) {
    const result = await this.otpService.showOtpModal(this.investorOTPDetails!, sendOtp);

    if (result.otp) {
      this.purchase.otp = result.otp;
      // await this.SubmitSwitch();
    }
    return result;
  }

  private navigateToDashboard(success: boolean = false) {
    if (success) {
      this.currentInvestorService.portfolioData!.resetPortfolioData();
       this.navigation.navigateToView(Dashboard);
    } else {
      this.navigation.navigateToView(ProductView);
    }
  }

  public async submitInstruction() {
    if (this.purchase.portfolioTypeID !== null) {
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
        // await this.tradeRequestApiClient.switch(this.purchase.toJSObject());
        this.otpService.currentModel = null;
        this.showSuccessModal = true;
      })
    } else {
      this.set({}); // new purchase
      this.notifications.addWarning("Issue during submition of switch", "Please try again", NotificationDuration.Long);
    }
  }
}