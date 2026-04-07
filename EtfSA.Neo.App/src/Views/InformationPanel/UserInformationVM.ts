import { NeoModel } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import { injectable } from "inversify";
import InfoPanelController from "../../App/Components/InfoPanel/InfoPanelController";
import { NotificationDuration } from "../../Models/Enums/NotificationDuration";
import ChangeOTPPreference from "../../Models/Security/ChangeOTPPreference";
import ChangePassword from "../../Models/Security/ChangePassword";
import AppLayout from "../../Services/AppLayout";
import { AppService, Types } from "../../Services/AppService";

@injectable()
@NeoModel
export default class UserInformationVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private authService = AppService.get(Types.Services.AppAuthenticationService),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private apiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        private investorService = AppService.get(Types.Services.CurrentInvestorService),
        private investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient)) {
        super(taskRunner);
    }

    public userInfoPanelController = new InfoPanelController();
    
    public passwordDetails: ChangePassword | null = null;

    public get userInfo() {
        return this.authService.user?.userInfo;
    }

    // Password

    public beginChangePassword() {
        this.passwordDetails = new ChangePassword();
        this.userInfoPanelController.forward("PasswordDetails");
    }

    public changePassword() {
        this.passwordDetails!.passwordError = null;

        AppLayout.globalTaskRunner!.run(async () => {

            const result = await this.apiClient.changePassword(this.passwordDetails!.toJSObject());
            if (!result.data.success) {
                const msg = result.data.apiValidationMessageList?.[0]?.detail;
                this.passwordDetails!.passwordError = msg ?? "An error occurred.";
            } else {
                this.notifications.addSuccess("Password Changed Successfully", "", NotificationDuration.Standard);
                this.passwordDetails = null;
                this.userInfoPanelController.beginHideInfoPanel();
            }
        });
    }

    // OTP Preference

    public otpChangeDetails: ChangeOTPPreference | null = null;

    public beginChangeOTPPreference() {
        if (this.userInfo?.pendingOtpType) {
            this.otpChangeDetails = new ChangeOTPPreference(this.userInfo.pendingOtpType);
            this.userInfoPanelController.forward("ChangeOTPPreference");
        }
    }

    public confirmChangeOTPPreference() {
        this.investorApiClient.beginChangeOTPMethod(this.otpChangeDetails!.newMethod, this.investorService.principalInvestorData?.investor!.investorID!);
        this.otpChangeDetails!.areYouSure = true;
    }

    public endChangeOTPPreference() {
        this.taskRunner.run(async () => {
            const result = await this.investorApiClient.endChangeOTPMethod(this.otpChangeDetails!.otp, this.investorService.principalInvestorData?.investor!.investorID!);
            if (result.data === "Success") {
                this.userInfo!.otpType = this.otpChangeDetails!.newMethod;
                this.userInfo!.pendingOtpType = null;
                this.userInfoPanelController.back("Home");

                this.notifications.addSuccess("OTP Preference", "Your OTP send method has been changed.", NotificationDuration.Standard);
            } else {

                this.notifications.addDanger("OTP Preference", result.data, NotificationDuration.Long);
            }
        });
    }
}