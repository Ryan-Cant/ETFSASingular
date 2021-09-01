import React from 'react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel, List, NotifyUtils, Data } from '@singularsystems/neo-core';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';
import Registration from '../Models/Registration';
import { injectable } from 'inversify';
import '../Styles/OTPComponent.scss'


export interface IOTPComponentProps {
    viewModel: OTPComponentVM;
    test?: number;
}

@injectable()
@NeoModel
export class OTPComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private etfSAApiClient = AppService.get(Types.ApiClients.EtfSAApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public OTP1?: number;
    public OTP2?: number;
    public OTP3?: number;
    public OTP4?: number;

}


@observer
export default class OTPComponent extends React.Component<IOTPComponentProps> {

    public render() {

        const viewModel = this.props.viewModel;

        return (
            <div>
            <div className="otpComponent">
                <p className="header">One Time Pin (OTP)</p>
                <p className="subHeader">Sent to your cellphone</p>
                <div className="otpInput">
                <Neo.FormGroup bind={viewModel.meta.OTP1} suppressLabel={true} style={{width: "20%", display: "inline-block"}} />
                <Neo.FormGroup bind={viewModel.meta.OTP2} suppressLabel={true} style={{width: "20%", display: "inline-block"}} />
                <Neo.FormGroup bind={viewModel.meta.OTP3} suppressLabel={true} style={{width: "20%", display: "inline-block"}} />
                <Neo.FormGroup bind={viewModel.meta.OTP4} suppressLabel={true} style={{width: "20%", display: "inline-block"}} />
                </div>
                <Neo.Button variant="link" className="resendLink" >DID NOT RECEIVE ONE?</Neo.Button>
            </div>
            </div>
        );
    }
}
