import { NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../App/Services/AppService';
import ForgotPassword from '../../Models/Security/ForgotPassword';

@NeoModel
export default class ForgotPasswordVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private secuirtyApiClient = AppService.get(Types.ApiClients.SecurityApiClient)) {

        super(taskRunner);
    }

    public async initialise() {

    }

    public forgotPassword: ForgotPassword = new ForgotPassword();

    public async resetPassword() {
        var response = await this.secuirtyApiClient.forgotPassword(this.forgotPassword.toJSObject())
        if (response.data){
            NotifyUtils.addSuccess("Password reset", "An email containing a verification link has been sent to your email address. Please click on this link within 24 hours in order to update your password.")
        }
    }
}