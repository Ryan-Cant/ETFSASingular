import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { ITaskRunner, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import { MaintenanceDocumentType } from '../../Models/Base/Enums/MaintenanceDocumentType';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';

export interface IMandataComponentProps {
    taskRunner: ITaskRunner;
    onRegisterStateChange: (state: RegistrationState) => void
}

@injectable()
@NeoModel
export class MandateComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public portfolioApiClient = AppService.get(Types.ApiClients.PortfolioApiClient),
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

    private viewModel = new MandateComponentVM();

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.CurrentRegistrationStateString = "Mandate"
        this.appLayout.TotalRegistrationStateString = "Completion"
        this.appLayout.sideBarState = "registration";
        this.appLayout.headerState = "show";
    }

    public async signMandates(){
        var response = await this.viewModel.portfolioApiClient.portfolioSign(this.viewModel.requireInvestmentAdvice);
        if (response.data.success){
            NotifyUtils.addSuccess("Mandates signed", "You have successfully signed all mandates linked to your investment profile", NotificationDuration.Standard)
            this.props.onRegisterStateChange(RegistrationState.AccountCreated);
        }
    }

    private downloadTermsAndConditions() {
        this.viewModel.taskRunner.run("Fetching Document", async () => {
            var response = await this.viewModel.documentApiClient.fetchMaintenanceDocument(MaintenanceDocumentType.TermsAndConditions);
            if (response) {
                const arr = new Uint8Array(response.data);
                const blob = new Blob([arr], { type: response.headers["content-type"] });
                let downloadUrl = URL.createObjectURL(blob),
                    filename = response.headers.x_filename;

                let a = document.createElement('a');
                if (typeof a.download === "undefined") {
                    window.location.href = downloadUrl;
                } else {
                    a.href = downloadUrl;
                    a.download = filename;
                    document.body.append(a);
                    a.click();
                }
            }
        });
    }

    private downloadAdviceMandate() {
        this.viewModel.taskRunner.run("Fetching Document", async () => {
            var response = await this.viewModel.documentApiClient.fetchMaintenanceDocument(MaintenanceDocumentType.InvestmentAdviceMandate);
            if (response) {
                const arr = new Uint8Array(response.data);
                const blob = new Blob([arr], { type: response.headers["content-type"] });
                let downloadUrl = URL.createObjectURL(blob),
                    filename = response.headers.x_filename;

                let a = document.createElement('a');
                if (typeof a.download === "undefined") {
                    window.location.href = downloadUrl;
                } else {
                    a.href = downloadUrl;
                    a.download = filename;
                    document.body.append(a);
                    a.click();
                }
            }
        });
    }

    public tcTextColor(){
        return this.viewModel.agreeToTerms ? "#369afe" : "#636e95";
    }

    public adviceTextColor(){
        return this.viewModel.requireInvestmentAdvice ? "#369afe" : "#636e95";
    }

    public render() {

        const viewModel = this.viewModel;
        return (
            <div>
                <section>
                    <div className="register-card">
                        <Neo.Card label="Sign your mandate" className={"mandate"}>
                            <p>Please sign and read the mandate below to proceed</p>

                            <Neo.FormGroup bind={viewModel.meta.agreeToTerms} label={"I agree to the terms"} style={{color: this.tcTextColor()}} ></Neo.FormGroup>
                            <Neo.Button variant="link" onClick={this.downloadTermsAndConditions.bind(this)}>Download terms and conditions</Neo.Button>

                            <Neo.FormGroup bind={viewModel.meta.requireInvestmentAdvice} label={"Do you need investment advice?"} style={{color: this.adviceTextColor()}} ></Neo.FormGroup>
                            <Neo.Button variant="link" onClick={this.downloadAdviceMandate.bind(this)}>Download advice mandate</Neo.Button>
                            <p style={{fontSize: "14px"}}>etfSA can act as your financial advisor. Annual fee 50BPS per annum.</p>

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


