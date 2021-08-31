import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';
import Registration from '../../Identity/Models/Security/Registration';

@NeoModel
export default class SignUpVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private etfSAApiClient = AppService.get(Types.ApiClients.EtfSAApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public registration = new Registration();

    public register = () => this.taskRunner.run(async () => {

        if (this.registration.cellphoneOtp) {
            this.registration.otpTypeId = 1;
        } else {
            this.registration.otpTypeId = 2;
        }

        var response = await this.etfSAApiClient.doRegistration(this.registration.toJSObject());
        if (response.data !== null) {
            if (response.data.success) {
                this.notifications.addSuccess("Registration Successful", "You have been successfully registered", NotificationDuration.Standard);
            }
            else {
                this.notifications.addDanger("Sign Up Error", "validation error", NotificationDuration.Standard);
            }
        }
    }).catch((ex: string) => {
        this.notifications.addDanger("Sign Up Error", "An error has occurred", NotificationDuration.Standard);
    })

    public switchOTP(emailOTP: boolean) {
        this.registration.emailOtp = false;
        this.registration.cellphoneOtp = false;
        if(emailOTP){
            this.registration.emailOtp = true;
        }
        else{
            this.registration.cellphoneOtp = true;
        }
    }


    public async initialise() {

    }
}