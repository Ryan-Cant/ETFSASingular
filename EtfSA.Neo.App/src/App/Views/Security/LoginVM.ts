import { Components, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../Services/AppService';
import { NotificationDuration } from '../../../Models/Enums/NotificationDuration'
import LoginDetails from '../../../Models/Security/LoginDetails';
import RegisterView from '../../../Registration/Views/RegisterView';
import LoginResult from '../../../Models/Security/LoginResult';
import Home from '../../../Home';
import { RegistrationState } from '../../../Models/Registration/Enums/RegistrationState'
import ForgotPasswordView from '../../../Registration/Views/ForgotPasswordView';

@NeoModel
export default class LoginVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        private authenticationService = AppService.get(Types.Services.AppAuthenticationService),
        private investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    ) {

        super(taskRunner);
    }

    public loginDetails = new LoginDetails();

    public signIn() {
        this.taskRunner.run(async (opt) => {
            opt.errorHandling = Components.ErrorDisplayType.ThrowError;
            const response = await this.securityApiClient.login(this.loginDetails.toJSObject());

            this.authenticationService.storeUser(LoginResult.fromJSObject<LoginResult>(response.data));

            this.notifications.addSuccess("Login Successful", null, NotificationDuration.Standard);

            this.registrationStateNavigation()

        }).catch((ex: string) => {
            this.notifications.addDanger("Login Error", "This account does not exist or your username and password do not match. Please make sure all fields are filled in correctly or reset your password.", NotificationDuration.Long);
            this.loginDetails.password = "";
        });
    }

    public register() {
        this.navigation.navigateToView(RegisterView);
    }

    // navigates to either the dashboard or registration page based on investors state
    public async registrationStateNavigation() {
        if (this.authenticationService.user?.investorID){
            const response = await this.investorApiClient.checkRegistrationState(this.authenticationService.user?.investorID);
            if(response){
                if (response.data.investorStatusID < RegistrationState.Mandate) {
                    this.navigation.navigateToView(RegisterView, response.data.investorStatusID)
                } else {
                    this.navigation.navigateToView(Home)
                }
            } else {
                return null;
            }
        }
        return null;
    }

    public forgotPassword(){
        this.navigation.navigateToView(ForgotPasswordView);
    }

}