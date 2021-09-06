import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../App/Services/AppService';
import { OTPComponentVM } from '../Components/OTPComponent';
import { RegistrationPersonalDetailsComponentVM } from '../Components/RegistrationPersonalDetailsComponent';
import Registration from '../Models/Registration';
import RegisterParams from '../Models/RegisterParams';
import OTPRegistrationVerification from '../Models/OTPRegistrationVerification';
import AccountTypeComponent, { AccountTypeComponentVM } from '../Components/AccountTypeComponent';
import { Investor } from '../Models/Investor';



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

	// public async load() {
	// 	const response = await this.taskRunner.waitFor(this.etfSAApiClient.fetchRegistration());
	// 	this.registration.set(response.data)
	// }

    public async initialise() {
        // this.load()
    }
}