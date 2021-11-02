import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { ITaskRunner, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import { MaintenanceDocumentType } from '../../Models/Base/Enums/MaintenanceDocumentType';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import Home from '../../Home';

export interface IAccountCreatedComponentProps {
    taskRunner: ITaskRunner
}

@injectable()
@NeoModel
export class AccountCreatedComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    initialise() {
    }
}

@observer
export default class AccountCreatedComponent extends React.Component<IAccountCreatedComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    private viewModel = new AccountCreatedComponentVM();

    componentDidMount() {
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public navigateToDashboard(){
        this.viewModel.navigation.navigateToView(Home)
    }

    public render() {

        const viewModel = this.viewModel;
        return (
            <div>
                <section>
                    <div className="account-created">
                        <Neo.Card label="Account Created">
                            <div className="col-md-8">
                                <Neo.Button className="dashboard-navigation" onClick={this.navigateToDashboard.bind(this)} >TAKE ME TO MY DASHBOARD</Neo.Button>
                            </div>
                        </Neo.Card>
                    </div>
                </section >
            </div >
        );
    }
}


