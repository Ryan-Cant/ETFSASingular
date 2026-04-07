import { AxiosUtils } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../Services/AppService';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration'
import LoginDetails from '../../Models/Security/LoginDetails';
import RegisterView from '../Registration/RegisterView';
import LoginResult from '../../Models/Security/LoginResult';
import Home from '../Dashboard/Dashboard';

export default class LoginVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        private authenticationService = AppService.get(Types.Services.AppAuthenticationService),
        private investorService = AppService.get(Types.Services.CurrentInvestorService),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    ) {

        super(taskRunner);
        this.makeObservable();
    }

    public loginDetails = new LoginDetails();

    public signIn() {
        this.taskRunner.run(async (opt) => {

            const response = await AxiosUtils.catchErrors(this.securityApiClient.login(this.loginDetails.toJSObject()));

            if (!response.success) {
                if (response.isNetworkError || response.isServerError) {
                    this.notifications.addDanger("Error", "An unknown error occurred, please try again in a few minutes.", NotificationDuration.Long);
                } else {
                    this.notifications.addDanger("Login Error", "This account does not exist or your username and password do not match. Please make sure all fields are filled in correctly or reset your password.", NotificationDuration.Long);
                    this.loginDetails.password = "";
                }
            } else {
                const appUser = this.authenticationService.storeUser(LoginResult.fromJSObject<LoginResult>(response.data));

                if (this.investorService.principalInvestorData) {
                    // Fetch full investor data (including portfolioList) from the dedicated endpoint
                    // rather than using the partial investor from the login response.
                    await this.investorService.principalInvestorData.fetchInvestor();
                }
    
                // The RouteView app component will redirect to the correct location if the user is in the wrong state.
                this.navigation.navigateToView(Home);
            }
        });
    }

    public register() {
        this.navigation.navigateToView(RegisterView);
    }
}