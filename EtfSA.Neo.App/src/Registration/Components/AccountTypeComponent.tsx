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

    public PortfolioSignTaxFree = new PortfolioSign()
    public PortfolioSignDiscrentionary = new PortfolioSign()
    public AccountOpened: boolean = false;
}

@observer
export default class AccountTypeComponent extends React.Component<IAccountTypeComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.AccountType
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Identification"
        this.appLayout.CurrentRegistrationStateString = "Account Type"
        this.appLayout.sideBarState = "registration";
        this.appLayout.headerState = "show";
    }

    public checkTypeValid() {
        if (this.props.viewModel.individualType && (this.props.viewModel.discretionaryInvestment || this.props.viewModel.taxFreeInvestment)) {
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
                    this.props.registerVM.registerParams.registrationState = RegistrationState.Identification;
                } else {
                    this.props.viewModel.notifications.addDanger("Investor", "An error occured when selecting your investor type. Please try again", NotificationDuration.Standard);
                }
            }
        }).catch((ex: string) => {
            this.props.viewModel.notifications.addDanger("Investor", "An error occured when selecting your investor type. Please try again", NotificationDuration.Standard);
        });
    }

    public async openPortfolio() {
        if (this.props.viewModel.meta.discretionaryInvestment) {
            this.props.viewModel.PortfolioSignDiscrentionary.investorID = this.props.registerVM.investor.investorID;
            this.props.viewModel.PortfolioSignDiscrentionary.portfolioTypeID = PortfolioType.Discretionary
            this.createPortfolio(this.props.viewModel.PortfolioSignDiscrentionary);
        };

        if (this.props.viewModel.meta.taxFreeInvestment) {
            this.props.viewModel.PortfolioSignTaxFree.investorID = this.props.registerVM.investor.investorID;
            this.props.viewModel.PortfolioSignTaxFree.portfolioTypeID = PortfolioType.TaxFree
            this.createPortfolio(this.props.viewModel.PortfolioSignTaxFree);
        };
        if (this.props.viewModel.AccountOpened) {
        }

    };

    public async createPortfolio(portfolioSign: PortfolioSign) {
        var response = await this.props.viewModel.portfolioApiClient.portfolioOpen(portfolioSign.toJSObject());
        var account = portfolioSign.portfolioTypeID === PortfolioType.TaxFree ? "Tax free" : "Discrentionary";
        if (response.data.success) {
            this.props.viewModel.notifications.addSuccess("Account Selected", account + " account selected successfully", NotificationDuration.Standard);
            this.props.viewModel.AccountOpened = true;
        } else {
            this.props.viewModel.notifications.addDanger("Account Selected", "An error occured when selecting your " + account + " account. Please retry resubmit", NotificationDuration.Standard);
            this.props.viewModel.AccountOpened = false;
        }
    }

    public render() {

        return (
            <div>
                <div className="accountTypeLabels">
                    <Neo.Card title="Choose your account type" >
                        <Neo.GridLayout md={1} lg={1}  >
                            <Neo.Input bind={this.props.viewModel.meta.individualType} label={"Individual (coming soon)"} />
                            <Neo.Input bind={this.props.viewModel.meta.minorType} label={"Minor (coming soon)"} disabled={true} />
                            <Neo.Input bind={this.props.viewModel.meta.companyType} label={"Company (coming soon)"} disabled={true} />
                            <Neo.Input bind={this.props.viewModel.meta.trustType} label={"Trust (coming soon)"} disabled={true} />
                            <Neo.Input bind={this.props.viewModel.meta.clubType} label={"Club/Association/Stokvel (coming soon)"} disabled={true} />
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
