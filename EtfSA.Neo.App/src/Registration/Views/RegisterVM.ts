import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../App/Services/AppService';
import { OTPComponentVM } from '../Components/OTPComponent';
import { RegistrationPersonalDetailsComponentVM } from '../Components/RegistrationPersonalDetailsComponent';
import Registration from '../Models/Registration';
import RegisterParams from '../Models/RegisterParams';
import OTPRegistrationVerification from '../Models/OTPRegistrationVerification';
import { AccountTypeComponentVM } from '../Components/AccountTypeComponent';
import Investor from '../Models/Investor';
import User from '../../Identity/Models/Security/User';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration';

@NeoModel
export default class RegisterVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private etfSAApiClient = AppService.get(Types.ApiClients.EtfSAApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    // components
    public registrationPersonalDetailsComponentVM = new RegistrationPersonalDetailsComponentVM(this.taskRunner);
    public oTPComponentVM = new OTPComponentVM(this.taskRunner);
    public accountTypeComponentVM = new AccountTypeComponentVM(this.taskRunner);

    public registration = new Registration();
    public investor = new Investor()

    //model parameters
    public registerParams = new RegisterParams();
    public otpRegistrationVerification = new OTPRegistrationVerification()

    public user = new User();

    public async setUser(userId: number) {
        if (userId && userId.toString() !== '0')  {
            this.user.userId = userId;
            var response = await this.taskRunner.waitFor(this.etfSAApiClient.fetchInvestor(this.user));
            if (response.data !== null) {
                console.log(response.data);
                this.investor.set(response.data);
                this.setRegistrationState()
            } else {
                this.notifications.addDanger("Investor", "Failed to fetch investor", NotificationDuration.Standard);
            }
        }
    }

    public async setRegistrationState() {
        var response = await this.taskRunner.waitFor(this.etfSAApiClient.checkRegistrationState(this.investor.toJSObject()));
        if (response.data) {
            console.log(response.data);
            this.registerParams.registrationState = response.data.investorStatusID + 1
        } else {
            this.notifications.addDanger("Investor", "Failed to fetch investor status", NotificationDuration.Standard);
        }
    }


}