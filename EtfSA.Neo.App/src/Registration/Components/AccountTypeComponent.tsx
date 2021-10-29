import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel } from '@singularsystems/neo-core';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { InvestorTypes } from '../../Models/Registration/Enums/InvestorTypes';
import { PortfolioSign } from '../../Models/Registration/Portfolio';
import { PortfolioType } from '../../Models/Registration/Enums/PortfolioType';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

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
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public portfolioApiClient = AppService.get(Types.ApiClients.PortfolioApiClient),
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

    public PortfolioSign = new PortfolioSign()
}

@observer
export default class AccountTypeComponent extends React.Component<IAccountTypeComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout); 

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.AccountType
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Identification"
        this.appLayout.CurrentRegistrationStateString = "Account Type"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public checkTypeValid() {
        if ((this.props.viewModel.individualType && this.props.viewModel.discretionaryInvestment && !this.props.viewModel.taxFreeInvestment) ||
            (this.props.viewModel.individualType && !this.props.viewModel.discretionaryInvestment && this.props.viewModel.taxFreeInvestment)) {
            return false;
        } else {
            return true;
        }
    }

    public updateAccountType() {
        this.props.viewModel.taskRunner.run(async () => {

            if (this.props.viewModel.individualType) {
                this.props.registerVM.investor.investorTypeID = InvestorTypes.Individual
            }
            var response = await this.props.viewModel.investorApiClient.updateInvestor(this.props.registerVM.investor.toJSObject());
            if (response.data !== null) {
                if (response.data.success) {
                    this.openPortfolio()
                } else {
                    this.props.viewModel.notifications.addDanger("OTP", "OTP Incorrect", NotificationDuration.Standard);
                }
            }
        }).catch((ex: string) => {
            this.props.viewModel.notifications.addDanger("OTP", "An error has occurred", NotificationDuration.Standard);
        });
    }

    public async openPortfolio() {
        this.props.viewModel.PortfolioSign.investorID = this.props.registerVM.investor.investorID;

        if (this.props.viewModel.discretionaryInvestment) {
            this.props.viewModel.PortfolioSign.portfolioTypeID = PortfolioType.Discretionary
        } else {
            this.props.viewModel.PortfolioSign.portfolioTypeID = PortfolioType.TaxFree
        }
        var response = await this.props.viewModel.portfolioApiClient.openPortfolio(this.props.viewModel.PortfolioSign.toJSObject());
        if (response.data !== null) {
            if (response.data.success) {
                this.props.registerVM.registerParams.registrationState = RegistrationState.Identification
                this.props.viewModel.notifications.addSuccess("Account Selected", "Account selected successfully", NotificationDuration.Standard);
            } else {
                this.props.viewModel.notifications.addDanger("Account Selected", "OTP Incorrect", NotificationDuration.Standard);
            }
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
                        <Neo.Button className="NextStep" onClick={this.updateAccountType.bind(this)} disabled={this.checkTypeValid()} >Next Step</Neo.Button>
                    </div>
                </div>
            </div>

        );
    }
}
