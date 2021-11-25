import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../Services/AppService';
import { RegistrationPersonalDetailsComponentVM } from './Components/RegistrationPersonalDetailsComponent';
import Registration from '../../Models/Registration/Registration';
import { AccountTypeComponentVM } from './Components/AccountTypeComponent';
import Investor from '../../Models/Registration/Investor';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

@NeoModel
export default class RegisterVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        private userProfileService = AppService.get(Types.Services.UserProfileService),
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
        const investorInfo = await this.userProfileService.getInvestorAsync();
        if (investorInfo) {
            this.registrationState = investorInfo.investorStatusID + 1;

            const response = await this.taskRunner.waitFor(this.investorApiClient.getInvestor());
            if (response.data !== null) {
                this.investor.set(response.data);
            } else {
                this.notifications.addDanger("Investor", "Failed to fetch investor", NotificationDuration.Standard);
            }
        } else {
            this.registrationState = RegistrationState.PersonalDetails;
        }
    }
}