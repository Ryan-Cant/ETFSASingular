import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../App/Services/AppService';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration'
import LoginDetail from '../Models/Security/LoginDetail';
import LoginResult from '../Models/Security/LoginResult';



@NeoModel
export default class LoginVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private etfSAApiClient = AppService.get(Types.ApiClients.EtfSAApiClient),
    ) {

        super(taskRunner);
    }

    public login = new LoginDetail();
    public loginResult = new LoginResult();
    public signIn = () => this.taskRunner.run(async () => {
        console.log(this.login.toJSObject());
        var response = await this.taskRunner.waitFor(this.etfSAApiClient.doLogin(this.login.toJSObject()));
        if (response.data !== null) {
            this.loginResult.set(response.data)
            console.log(this.loginResult);
            this.notifications.addSuccess("Login Successful", null, NotificationDuration.Standard);
        }
    }).catch((ex: string) => {
        this.notifications.addDanger("Login Error", "this pword/username failed", NotificationDuration.Standard);
    })

    public async initialise() {

    }
}