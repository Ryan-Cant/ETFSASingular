import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

export interface IPoliticalSensitivityComponentProps {
    viewModel: PoliticalSensitivityComponentVM;
    registerVM: RegisterVM;
}

@injectable()
@NeoModel
export class PoliticalSensitivityComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

}

@observer
export default class PoliticalSensitivityComponent extends React.Component<IPoliticalSensitivityComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.PoliticalSensitivity
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Proof of residence"
        this.appLayout.CurrentRegistrationStateString = "Political Sensitivity"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public render() {

        return (
            <div>

            </div>
        );
    }
}
