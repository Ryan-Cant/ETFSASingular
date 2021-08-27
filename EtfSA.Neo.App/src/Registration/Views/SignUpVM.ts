import { NeoModel, Utils } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { clearObserving } from 'mobx/lib/internal';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';
import Registration from '../../Identity/Models/Security/Registration';
import APIResponse from '../../Identity/Models/Security/APIResponse';
import ChooseAccountTypeView from './ChooseAccountTypeView';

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

        if (this.registration.CellphoneOtp) {
            this.registration.OTPTypeId = 1;
        } else {
            this.registration.OTPTypeId = 2;
        }

        var response = await this.etfSAApiClient.doRegistration(this.registration.toJSObject());
        if (response.data !== null) {
            if (response.data.Success) {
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
        this.registration.EmailOtp = false;
        this.registration.CellphoneOtp = false;
        if(emailOTP){
            this.registration.EmailOtp = true;
        }
        else{
            this.registration.CellphoneOtp = true;
        }
    }


    public async initialise() {

    }
}