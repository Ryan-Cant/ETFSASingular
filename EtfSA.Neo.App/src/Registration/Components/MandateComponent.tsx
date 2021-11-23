import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { ITaskRunner, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import { MaintenanceDocumentType } from '../../Models/Base/Enums/MaintenanceDocumentType';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { AxiosResponse } from 'axios';

export interface IMandataComponentProps {
    taskRunner: ITaskRunner;
    onRegisterStateChange: (state: RegistrationState) => void;
}

@injectable()
@NeoModel
export class MandateComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public portfolioApiClient = AppService.get(Types.ApiClients.PortfolioApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public agreeToTerms: boolean = false;

    public requireInvestmentAdvice: boolean = false;

    initialise() {
    }
}

@observer
export default class MandateComponent extends React.Component<IMandataComponentProps> {

    private viewModel = new MandateComponentVM();

    public async signMandates() {
        this.viewModel.taskRunner.run("Signing Mandates", async () => {
        var response = await this.viewModel.portfolioApiClient.portfolioSign(this.viewModel.requireInvestmentAdvice);
        if (response.data.success) {
            NotifyUtils.addSuccess("Mandates signed", "You have successfully signed all mandates linked to your investment profile", NotificationDuration.Standard);
            this.props.onRegisterStateChange(RegistrationState.AccountCreated);
        }
    });
    }

    private async convertDocumentAndDownload(response: AxiosResponse<ArrayBuffer>) {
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

    private downloadMaintenanceDocument(maintenanceDocumentType: MaintenanceDocumentType) {
        this.viewModel.taskRunner.run("Fetching Document", async () => {
            var response = await this.viewModel.documentApiClient.fetchMaintenanceDocument(maintenanceDocumentType);
            if (response) {
                this.convertDocumentAndDownload(response);
            }
        });
    }

    private tcTextColor() {
        return this.viewModel.agreeToTerms ? "#369afe" : "#636e95";
    }

    private adviceTextColor() {
        return this.viewModel.requireInvestmentAdvice ? "#369afe" : "#636e95";
    }

    public render() {

        const viewModel = this.viewModel;
        return (
            <div>
                <section>
                    <div className="register-mandate">
                        <Neo.Card label="Sign your mandate" className={"mandate"}>
                            <p>Please sign and read the mandate below to proceed</p>

                            <Neo.FormGroup className="mb-1" bind={viewModel.meta.agreeToTerms} label={"I agree to the terms"} style={{ color: this.tcTextColor() }} ></Neo.FormGroup>
                            <a href="/" onClick={e => {this.downloadMaintenanceDocument(MaintenanceDocumentType.TermsAndConditions); e.preventDefault() }}>
                                Download terms and conditions
                            </a>

                            <Neo.FormGroup className="mt-3 mb-1" bind={viewModel.meta.requireInvestmentAdvice} label={"Do you need investment advice?"} style={{ color: this.adviceTextColor() }} ></Neo.FormGroup>
                            <a href="/" onClick={e => { this.downloadMaintenanceDocument(MaintenanceDocumentType.InvestmentAdviceMandate); e.preventDefault() }}>
                                Download advice mandate
                            </a>
                            <p className="mt-3 financial-advisor-text">etfSA can act as your financial advisor. Annual fee 50BPS per annum.</p>

                            <div className="my-4">
                                <Neo.Button className="next-step" onClick={this.signMandates.bind(this)} disabled={!viewModel.agreeToTerms} >NEXT STEP</Neo.Button>
                            </div>
                        </Neo.Card>
                    </div>
                </section >
            </div >
        );
    }
}