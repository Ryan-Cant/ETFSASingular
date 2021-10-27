import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

export interface IMandataComponentProps {
    viewModel: MandateComponentVM;
    registerVM: RegisterVM;
}

@injectable()
@NeoModel
export class MandateComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public countryApiClient = AppService.get(Types.ApiClients.CountryApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public agreeToTerms: boolean = false;

    public requireInvestmentAdvice: boolean = false;

    initialise() {
    }
}

@observer
export default class MandateComponent extends React.Component<IMandataComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.CurrentRegistrationStateString = "Mandate"
        this.appLayout.TotalRegistrationStateString = "Completion"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public signMandates(){

    }


    public render() {

        const viewModel = this.props.viewModel;
        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card label="Sign your mandate" className={"mandate"}>
                            <p>Please sign and read the mandate below to proceed</p>

                            <Neo.FormGroup bind={viewModel.meta.agreeToTerms} label={"I agree to the terms"} ></Neo.FormGroup>
                            <Neo.Button variant="link" onClick={viewModel.documentApiClient.getDebitOrderAuthorityUploadUrl}>Download terms and conditions</Neo.Button>

                            <Neo.FormGroup bind={viewModel.meta.requireInvestmentAdvice} label={"Do you need investment advice?"} ></Neo.FormGroup>
                            <Neo.Button variant="link" onClick={viewModel.documentApiClient.getDebitOrderAuthorityUploadUrl}>Download terms and conditions</Neo.Button>
                            <p>etfSA can act as your financial advisor. Annual fee 50BPS per annum.</p>

                            <div className="col-md-8">
                                <Neo.Button className="next-step" onClick={this.signMandates.bind(this)} disabled={!viewModel.agreeToTerms} >NEXT STEP</Neo.Button>
                            </div>
                        </Neo.Card>
                    </div>
                </section >
            </div >
        );
    }
}


