import { NeoModel } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import { injectable } from "inversify";
import InfoPanelController from "../../App/Components/InfoPanel/InfoPanelController";
import { NotificationDuration } from "../../Models/Enums/NotificationDuration";
import ChangePassword from "../../Models/Security/ChangePassword";
import AppLayout from "../../Services/AppLayout";
import { AppService, Types } from "../../Services/AppService";

@injectable()
@NeoModel
export default class UserInformationVM extends Views.ViewModelBase {

    constructor(
        private authService = AppService.get(Types.Services.AppAuthenticationService),
        private globalNotifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private apiClient = AppService.get(Types.ApiClients.SecurityApiClient)) {
        super();
    }

    public userInfoPanelController = new InfoPanelController();
    
    public passwordDetails: ChangePassword | null = null;

    public get userInfo() {
        return this.authService.user?.userInfo;
    }

    public beginChangePassword() {
        this.passwordDetails = new ChangePassword();
        this.userInfoPanelController.forward("PasswordDetails");
    }

    public changePassword() {
        this.passwordDetails!.passwordError = null;

        AppLayout.globalTaskRunner!.run(async () => {

            const result = await this.apiClient.changePassword(this.passwordDetails!.toJSObject());
            if (result.data) {
                this.passwordDetails!.passwordError = result.data;
            } else {
                this.globalNotifications.addSuccess("Password Changed Successfully", "", NotificationDuration.Standard);
                this.passwordDetails = null;
                this.userInfoPanelController.beginHideInfoPanel();
            }
        });
    }
}