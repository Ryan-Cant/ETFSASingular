import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../App/Services/AppService';
import { OTPComponentVM } from '../Components/OTPComponent';
import { RegistrationPersonalDetailsComponentVM } from '../Components/RegistrationPersonalDetailsComponent';
import Registration from '../../Models/Registration/Registration';
import RegisterParams from '../../Models/Registration/RegisterParams';
import OTPRegistrationVerification from '../../Models/Security/OTPRegistrationVerification';
import { AccountTypeComponentVM } from '../Components/AccountTypeComponent';
import Investor from '../../Models/Registration/Investor';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { IdentificationComponentVM } from '../Components/IdentificationComponent';
import { PoliticalSensitivityComponentVM } from '../Components/PoliticalSensitivity';
import { ProofOfResidenceComponentVM } from '../Components/ProofOfResidenceComponent';
import { BankDetailsComponentVM } from '../Components/BankDetailsComponent';
import { TaxDetailsComponentVM } from '../Components/TaxDetailsComponent';
import { MandateComponentVM } from '../Components/MandateComponent';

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

    // components
    public registrationPersonalDetailsComponentVM = new RegistrationPersonalDetailsComponentVM(this.taskRunner);
    public oTPComponentVM = new OTPComponentVM(this.taskRunner);
    public accountTypeComponentVM = new AccountTypeComponentVM(this.taskRunner);
    public identificationComponentVM = new IdentificationComponentVM(this.taskRunner);
    public politicalSensitivityComponentVM = new PoliticalSensitivityComponentVM(this.taskRunner);
    public proofOfResidenceComponentVM = new ProofOfResidenceComponentVM(this.taskRunner);
    public bankDetailsComponentVM = new BankDetailsComponentVM(this.taskRunner);
    public taxDetailsComponentVM = new TaxDetailsComponentVM(this.taskRunner);
    public mandateComponentVM = new MandateComponentVM(this.taskRunner);

    public registration = new Registration();
    public investor = new Investor()

    //model parameters
    public registerParams = new RegisterParams();
    public otpRegistrationVerification = new OTPRegistrationVerification()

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
        this.registerParams.registrationState = 1;
    }
    }

    public async setRegistrationState() {
        var response = await this.taskRunner.waitFor(this.investorApiClient.checkRegistrationState(this.investor.investorID));
        if (response.data) {
            this.registerParams.registrationState = response.data.investorStatusID + 1
        } else {
            this.notifications.addDanger("Investor", "Failed to fetch investor status", NotificationDuration.Standard);
        }
    }
}