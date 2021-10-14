import { Components, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';

@NeoModel
export default class RegistrationActivationVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    ) {
        super(taskRunner);
    }

    public token: string = "";
    public registrationSuccessful?: boolean;

    public setToken(token: string) {
        this.token = token;
        this.activateRegistration()
    }

    public activateRegistration() {
        this.taskRunner.run(async (opt) => {
            opt.errorHandling = Components.ErrorDisplayType.ThrowError;
            console.log(this.token);
            var response = await this.securityApiClient.activateRegistationEmail(this.token);
            if (response.data) {
                if(response.data.success){
                    this.notifications.addSuccess("Registration Successful", null, NotificationDuration.Long);
                    this.registrationSuccessful = true;
                } else {
                    this.registrationSuccessful = false;
                }
            }
        }).catch((ex: string) => {
            this.notifications.addDanger("Registration Error", "The link provided does not exist or has expired.", NotificationDuration.Standard);
        });
    }

}