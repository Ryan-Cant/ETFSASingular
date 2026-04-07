import { AxiosUtils } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';
import LoginDetails from '../../../Models/Security/LoginDetails';
import LoginResult from '../../../Models/Security/LoginResult';

export default class AdminLoginVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        private authenticationService = AppService.get(Types.Services.AppAuthenticationService),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    ) {
        super(taskRunner);
        this.makeObservable();
    }

    public loginDetails = new LoginDetails();

    public signIn() {
        this.taskRunner.run(async () => {

            const response = await AxiosUtils.catchErrors(this.securityApiClient.login(this.loginDetails.toJSObject()));

            if (!response.success) {
                if (response.isNetworkError || response.isServerError) {
                    this.notifications.addDanger("Error", "An unknown error occurred, please try again in a few minutes.");
                } else {
                    this.notifications.addDanger("Login Error", "Invalid credentials. Please check your username and password.");
                    this.loginDetails.password = "";
                }
            } else {
                const loginResult = LoginResult.fromJSObject<LoginResult>(response.data);

                if (!loginResult.administrator) {
                    this.notifications.addDanger("Access Denied", "This account does not have administrator access.");
                    return;
                }

                this.authenticationService.storeUser(loginResult);
                const redirectPath = this.authenticationService.pendingRedirectPath;
                if (redirectPath.startsWith("/admin")) {
                    await this.authenticationService.endSignIn();
                } else {
                    this.navigation.navigateInternal("/admin");
                }
            }
        });
    }
}
