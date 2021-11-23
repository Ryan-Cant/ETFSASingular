import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../App/Services/AppService';
import { RegistrationPersonalDetailsComponentVM } from '../Components/RegistrationPersonalDetailsComponent';
import Registration from '../../Models/Registration/Registration';
import { AccountTypeComponentVM } from '../Components/AccountTypeComponent';
import Investor from '../../Models/Registration/Investor';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

@NeoModel
export default class RegisterVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        private authenticationService = AppService.get(Types.Services.AppAuthenticationService),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public registration = new Registration();
    public investor = new Investor()

    public registrationState: number = RegistrationState.PersonalDetails;

    // components
    public registrationPersonalDetailsComponentVM = new RegistrationPersonalDetailsComponentVM(this);
    public accountTypeComponentVM = new AccountTypeComponentVM(this.taskRunner);

    public async initialise() {
        if (this.authenticationService.user?.investorID) {
            const response = await this.taskRunner.waitFor(this.investorApiClient.fetchInvestor());
            if (response.data !== null) {
                this.investor.set(response.data);
                this.setRegistrationState()
            } else {
                this.notifications.addDanger("Investor", "Failed to fetch investor", NotificationDuration.Standard);
            }
        } else {
            this.registrationState = RegistrationState.PersonalDetails;
        }
    }

    public async setRegistrationState() {
        var response = await this.taskRunner.waitFor(this.investorApiClient.checkRegistrationState(this.investor.investorID));
        if (response.data) {
            this.registrationState = response.data.investorStatusID + 1
        } else {
            this.notifications.addDanger("Investor", "Failed to fetch investor status", NotificationDuration.Standard);
        }
    }
}