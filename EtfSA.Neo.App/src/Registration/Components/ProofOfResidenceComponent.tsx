import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { ITaskRunner, NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

export interface IProofOfResidenceComponentProps {
    taskRunner: ITaskRunner;
    onRegisterStateChange: (state: RegistrationState) => void
}

@injectable()
@NeoModel
export class ProofOfResidenceComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

}

@observer
export default class ProofOfResidenceComponent extends React.Component<IProofOfResidenceComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    private viewModel = new ProofOfResidenceComponentVM();

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.ProofOfResidence
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Bank details"
        this.appLayout.CurrentRegistrationStateString = "Proof of residence"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public render() {

        return (
            <div>
                <section>
                    
                </section>
            </div >
        );
    }
}
