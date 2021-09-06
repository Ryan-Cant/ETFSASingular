import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel } from '@singularsystems/neo-core';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';
import Registration from '../Models/Registration';
import { injectable } from 'inversify';
import { OTPComponentVM } from './OTPComponent';
import RegisterVM from '../Views/RegisterVM';
import { OtpType } from '../Models/Enums/OtpType';
import '../Styles/AccountTypeComponent.scss'

export interface IAccountTypeComponentProps {
    viewModel: AccountTypeComponentVM;
    registerVM: RegisterVM;
}

@injectable()
@NeoModel
export class AccountTypeComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public etfSAApiClient = AppService.get(Types.ApiClients.EtfSAApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public individualType: boolean = false;
    public minorType: boolean = false;
    public companyType: boolean = false;
    public trustType: boolean = false;
    public clubType: boolean = false;
    public discretionaryInvestment: boolean = false;
    public taxFreeInvestment: boolean = false;

}


@observer
export default class AccountTypeComponent extends React.Component<IAccountTypeComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = "2"
        this.appLayout.TotalRegistrationState = "8"
        this.appLayout.TotalRegistrationStateString = "Identification"
        this.appLayout.CurrentRegistrationStateString = "Account Type"
    }

    public checkTypeValid() {
        if ((this.props.viewModel.individualType && this.props.viewModel.discretionaryInvestment && !this.props.viewModel.taxFreeInvestment) ||
            (this.props.viewModel.individualType && !this.props.viewModel.discretionaryInvestment && this.props.viewModel.taxFreeInvestment)) {
            return false;
        } else {
            return true;
        }
    }

    public render() {

        return (
            <div>
                <div className="accountTypeLabels">
                    <Neo.Card title="Choose your account type" >
                        <Neo.GridLayout md={1} lg={1}  >
                            <Neo.Input bind={this.props.viewModel.meta.individualType} label={"Individual"} />
                            <Neo.Input bind={this.props.viewModel.meta.minorType} label={"Minor"} disabled={true} />
                            <Neo.Input bind={this.props.viewModel.meta.companyType} label={"Company"} disabled={true} />
                            <Neo.Input bind={this.props.viewModel.meta.trustType} label={"Trust"} disabled={true} />
                            <Neo.Input bind={this.props.viewModel.meta.clubType} label={"Club/Association/Stokvel"} disabled={true} />
                        </Neo.GridLayout>
                    </Neo.Card>

                    <Neo.Card title="Your investment type" >
                        <Neo.GridLayout md={1} lg={1}  >
                            <Neo.Input bind={this.props.viewModel.meta.discretionaryInvestment} label={"Discretionary"} />
                            <Neo.Input bind={this.props.viewModel.meta.taxFreeInvestment} label={"Tax Free"} />
                        </Neo.GridLayout>
                    </Neo.Card>

                    <div className="col-md-8">
                        <Neo.Button className="NextStep" disabled={this.checkTypeValid()} >Next Step</Neo.Button>
                    </div>
                </div>
            </div>

        );
    }
}
