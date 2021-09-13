import { Components, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../App/Services/AppService';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration'
import LoginDetail from '../Models/Security/LoginDetail';
import LoginResult from '../Models/Security/LoginResult';
import RegisterView from '../../Registration/Views/RegisterView';

@NeoModel
export default class LoginVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private etfSAApiClient = AppService.get(Types.ApiClients.EtfSAApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
    ) {

        super(taskRunner);
    }

    public login = new LoginDetail();
    public loginResult = new LoginResult();
    public token: string = ""
    public signIn() {
        this.taskRunner.run(async (opt) => {
            opt.errorHandling = Components.ErrorDisplayType.ThrowError;
            var response = await this.etfSAApiClient.doLogin(this.login.toJSObject());
            if (response.data !== null) {
                this.loginResult.set(response.data)
                this.notifications.addSuccess("Login Successful", null, NotificationDuration.Long);
                this.navigation.navigateToView(RegisterView, { userId: this.loginResult.userID as number });
            }
        }).catch((ex: string) => {
            this.notifications.addDanger("Login Error", "This account does not exist or your username and password do not match. Please make sure all fields are filled in correctly or reset your password.", NotificationDuration.Standard);
        });
    }

    public register() {
        this.navigation.navigateToView(RegisterView, { userId: 0 });
    }

}