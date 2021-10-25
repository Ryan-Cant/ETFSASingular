import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { Data, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import APIResponse from '../../Models/APIResponse';
import InvestorBankDetail from '../../Models/Base/InvestorBankDetail';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import MaintenanceDocType from '../../Models/Base/MaintenanceDocType';
import { MaintenanceDocumentType } from '../../Models/Base/Enums/MaintenanceDocumentType';
import { DisplayMode } from '@singularsystems/neo-core/dist/Validation';

export interface IBankDetailsComponentProps {
    viewModel: BankDetailsComponentVM;
    registerVM: RegisterVM;
}

@injectable()
@NeoModel
export class BankDetailsComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public bankApiClient = AppService.get(Types.ApiClients.BankApiClient),
        public bankAccountTypeApiClient = AppService.get(Types.ApiClients.BankAccountTypeApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public allowedExtensions: string[] = [".jpeg", ".pdf",];

    public investorBankDetail = new InvestorBankDetail();

    public investorThirdPartyBankDetail = new InvestorBankDetail();

    public addThirdPartyDetails: boolean = false;

    public bankList = new Data.ApiClientDataSource(this.bankApiClient.getBankList);

    public bankAccountTypeList = new Data.ApiClientDataSource(this.bankAccountTypeApiClient.getBankAccountTypeList);

    public debitOrderAuthorityUploaded: boolean = false;

    public saveErrorOccured: boolean = false;

    initialise() {
    }
}

@observer
export default class BankDetailsComponent extends React.Component<IBankDetailsComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    private thirdPartyBankDetailID: number = 0;
    private thirdPartyDocumentId: number = 0;

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.BankDetails
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "3rd party bank details"
        this.appLayout.CurrentRegistrationStateString = "Bank details"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    afterUpload(APIResponse: APIResponse) {
        if (APIResponse.success) {
            this.props.viewModel.debitOrderAuthorityUploaded = true;
            this.props.viewModel.investorThirdPartyBankDetail.documentID = parseInt(APIResponse.additionalData)
            NotifyUtils.addSuccess("Debit Order Authority", "You have successfully uploaded your debit order authority", NotificationDuration.Standard)
        }
    }

    private setBranchCode() {
        if (this.props.viewModel.investorBankDetail.bankID && this.props.viewModel.bankList.data.length > 0 && this.props.viewModel.investorBankDetail.bankID !== 0) {
            var defaultBranchCode = this.props.viewModel.bankList.data.find(x => x.bankID === this.props.viewModel.investorBankDetail.bankID)?.defaultBranchCode
            if (defaultBranchCode) {
                this.props.viewModel.investorBankDetail.branchCode = defaultBranchCode
            }
        }
    }

    private setThirdPartyBranchCode() {
        if (this.props.viewModel.investorThirdPartyBankDetail.bankID && this.props.viewModel.bankList.data.length > 0 && this.props.viewModel.investorThirdPartyBankDetail.bankID !== 0) {
            var defaultBranchCode = this.props.viewModel.bankList.data.find(x => x.bankID === this.props.viewModel.investorThirdPartyBankDetail.bankID)?.defaultBranchCode
            if (defaultBranchCode) {
                this.props.viewModel.investorThirdPartyBankDetail.branchCode = defaultBranchCode
            }
        }
    }

    private setThirdPartyCapture() {
        if (this.props.viewModel.addThirdPartyDetails) {
            this.appLayout.CurrentRegistrationStateString = "3rd party bank details"
            this.appLayout.TotalRegistrationStateString = "Tax details"
        }
        if (!this.props.viewModel.addThirdPartyDetails) {
            this.appLayout.CurrentRegistrationStateString = "Bank details"
            this.appLayout.TotalRegistrationStateString = "3rd party bank details"
        }
        this.setThirdParty()
    }

    private downloadDebitOrderAuthorityForm() {
        this.props.viewModel.taskRunner.run("Fetching Document", async () => {
            var response = await this.props.viewModel.documentApiClient.fetchMaintenanceDocument(MaintenanceDocumentType.DebitOrderAuthority);
            console.log(response)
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

    private updateInvestorBankDetails() {
        this.props.viewModel.taskRunner.run("Updating Bank Detail(s)", async () => {

            if (this.props.viewModel.investorBankDetail.isValid) {
                var response = await this.props.viewModel.investorApiClient.updateInvestorBankDetail(this.props.viewModel.investorBankDetail.toJSObject());
                if (response.data.success) {
                    NotifyUtils.addSuccess("Success", "You have successfully uploaded your bank details", NotificationDuration.Standard)
                } else {
                    this.props.viewModel.saveErrorOccured = true
                }
            }

            if (this.props.viewModel.addThirdPartyDetails && this.props.viewModel.debitOrderAuthorityUploaded && this.props.viewModel.investorThirdPartyBankDetail.isValid) {
                var response = await this.props.viewModel.investorApiClient.updateInvestorBankDetail(this.props.viewModel.investorThirdPartyBankDetail.toJSObject());
                if (response.data.success) {
                    NotifyUtils.addSuccess("Success", "You have successfully uploaded your bank details", NotificationDuration.Standard)
                } else {
                    this.props.viewModel.saveErrorOccured = true
                }
            }

            if (!this.props.viewModel.saveErrorOccured) {
                this.props.registerVM.registerParams.registrationState = RegistrationState.TaxDetails;
            }

        })
    }

    private checkIfValid() {
        if (this.props.viewModel.investorBankDetail.isValid && !this.props.viewModel.addThirdPartyDetails) {
            return false;
        } else if (this.props.viewModel.investorBankDetail.isValid && this.props.viewModel.addThirdPartyDetails &&
            this.props.viewModel.investorThirdPartyBankDetail.isValid && this.props.viewModel.debitOrderAuthorityUploaded) {
            return false;
        }
        return true;
    }

    private setThirdParty() {
        this.props.viewModel.investorThirdPartyBankDetail.isThirdParty = this.props.viewModel.addThirdPartyDetails;
    }

    public render() {

        const viewModel = this.props.viewModel;
        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card title="Your bank details" className={"proof-of-residence"} >
                            <Neo.Form validationDisplayMode={DisplayMode.Always} >
                                <Neo.GridLayout md={1} lg={1}  >
                                    <Neo.FormGroup bind={viewModel.investorBankDetail.meta.bankID} onChange={this.setBranchCode.bind(this)} select={{ itemSource: this.props.viewModel.bankList }} />
                                    <Neo.FormGroup bind={viewModel.investorBankDetail.meta.bankAccountTypeID} select={{ itemSource: this.props.viewModel.bankAccountTypeList }} />
                                    <Neo.FormGroup bind={viewModel.investorBankDetail.meta.accountNo} label={"Account Number"} />
                                    <Neo.FormGroup display={viewModel.investorBankDetail.meta.branchCode} label={"Branch code"} />
                                    <Neo.FormGroup bind={viewModel.meta.addThirdPartyDetails} label={"Would you like to add a 3rd party bank account for debit orders?"} onChange={this.setThirdPartyCapture.bind(this)} />
                                </Neo.GridLayout>
                            </Neo.Form>
                        </Neo.Card>

                        <Neo.Card title="Adding a 3rd party bank account for debit orders" hidden={!this.props.viewModel.addThirdPartyDetails}>
                            <Neo.Form validationDisplayMode={DisplayMode.Always} >
                                <Neo.FormGroup bind={viewModel.investorThirdPartyBankDetail.meta.thirdPartyFirstName} label={"Account holder first name(s)"} />
                                <Neo.FormGroup bind={viewModel.investorThirdPartyBankDetail.meta.thirdPartySurname} label={"Account holder surname"} />
                                <Neo.FormGroup bind={viewModel.investorThirdPartyBankDetail.meta.bankID} onChange={this.setThirdPartyBranchCode.bind(this)} select={{ itemSource: this.props.viewModel.bankList }} />
                                <Neo.FormGroup bind={viewModel.investorThirdPartyBankDetail.meta.bankAccountTypeID} select={{ itemSource: this.props.viewModel.bankAccountTypeList }} />
                                <Neo.FormGroup bind={viewModel.investorThirdPartyBankDetail.meta.accountNo} label={"Account Number"} />
                                <Neo.FormGroup display={viewModel.investorThirdPartyBankDetail.meta.branchCode} label={"Branch code"} />
                                <Neo.FormGroup bind={viewModel.investorThirdPartyBankDetail.meta.thirdPartyIDNo} label={"ID Number"} />
                            </Neo.Form>
                        </Neo.Card>
                        <div className="debit-order-authority">
                            <Neo.Card title="Debit order authority" hidden={!this.props.viewModel.addThirdPartyDetails} className="upload-proof-of-address" >
                                <p>You will need to download, complete and upload the form below</p>
                                <Neo.Button variant="link" className="download-order-authority" onClick={this.downloadDebitOrderAuthorityForm.bind(this)}>DOWNLOAD DEBIT ORDER AUTHORITY FORM</Neo.Button>
                                <p className="upload-completed-form" style={{ fontWeight: 900, marginTop: 0 }} >Upload completed debit order authority form</p>
                                <Neo.FileContext
                                    uploadEndpoint={viewModel.documentApiClient.getDebitOrderAuthorityUploadUrl()}
                                    afterUpload={this.afterUpload.bind(this)}
                                    allowedExtensions={viewModel.allowedExtensions}
                                    taskRunnerLoadingText={"Uploading Proof of Address"}
                                >
                                    <Neo.FileDropArea>
                                        <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                        <p className="upload-text">Drag your file here or browse to {!viewModel.debitOrderAuthorityUploaded ? "upload" : "update"}.</p>
                                        <p className="file-type-text">Jpeg or pdf</p>
                                        <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                    </Neo.FileDropArea>
                                </Neo.FileContext>
                            </Neo.Card>

                            <Neo.Card>
                                <div className="col-md-8">
                                    <Neo.Button className="NextStep" onClick={this.updateInvestorBankDetails.bind(this)} disabled={this.checkIfValid()} >Next Step</Neo.Button>
                                </div>
                            </Neo.Card>
                        </div>
                    </div>
                </section>
            </div >
        );
    }
}


