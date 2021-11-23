import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { Data, ITaskRunner, Model, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
// eslint-disable-next-line
import APIResponse from '../../Models/APIResponse';
import InvestorBankDetail from '../../Models/Base/InvestorBankDetail';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { MaintenanceDocumentType } from '../../Models/Base/Enums/MaintenanceDocumentType';
import Bank from '../../Models/Base/Bank';

export interface IBankDetailsComponentProps {
    taskRunner: ITaskRunner;
    onRegisterStateChange: (state: RegistrationState) => void;
}

@injectable()
@NeoModel
export class BankDetailsComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        private bankApiClient = AppService.get(Types.ApiClients.BankApiClient),
        private bankAccountTypeApiClient = AppService.get(Types.ApiClients.BankAccountTypeApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public allowedExtensions: string[] = [".jpg", ".jpeg", ".pdf",];

    public investorBankDetail = new InvestorBankDetail();

    public investorThirdPartyBankDetail: InvestorBankDetail | null = null;

    public get addThirdPartyDetails() {
        return this.investorThirdPartyBankDetail !== null;
    }
    public set addThirdPartyDetails(value: boolean) {
        if (value) {
            const investorThirdPartyBankDetail = new InvestorBankDetail();
            investorThirdPartyBankDetail.isThirdParty = true;
            this.investorThirdPartyBankDetail = investorThirdPartyBankDetail;
        } else {
            this.investorThirdPartyBankDetail = null;
        }
    }

    public static setBranchCode(bankDetail: InvestorBankDetail, bank?: Model.PlainObject<Bank> | null) {
        if (bank && bank.defaultBranchCode) {
            bankDetail.branchCode = bank.defaultBranchCode;
        }
    }

    public bankList = new Data.ApiClientDataSource(this.bankApiClient.getBankList);

    public bankAccountTypeList = new Data.ApiClientDataSource(this.bankAccountTypeApiClient.getBankAccountTypeList);

    public debitOrderAuthorityUploaded: boolean = false;

    public saveErrorOccured: boolean = false;

    initialise() {
    }
}

@observer
export default class BankDetailsComponent extends React.Component<IBankDetailsComponentProps> {

    private viewModel = new BankDetailsComponentVM();

    private afterUpload(apiResponse: APIResponse) {
        if (apiResponse.success && this.viewModel.investorThirdPartyBankDetail) {
            this.viewModel.debitOrderAuthorityUploaded = true;
            this.viewModel.investorThirdPartyBankDetail.documentID = parseInt(apiResponse.additionalData);
            NotifyUtils.addSuccess("Debit Order Authority", "You have successfully uploaded your debit order authority", NotificationDuration.Standard);
        }
    }

    private async downloadDebitOrderAuthorityForm() {
        this.viewModel.taskRunner.run("Downloading Debit Order Authority Form", async (opt) => {
            var response = await this.viewModel.documentApiClient.fetchMaintenanceDocument(MaintenanceDocumentType.DebitOrderAuthority);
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
        this.viewModel.taskRunner.run("Updating Bank Details", async () => {

            if (this.viewModel.investorBankDetail.isValid) {
                var primaryBankDetailResponse = await this.viewModel.investorApiClient.updateInvestorBankDetail(this.viewModel.investorBankDetail.toJSObject());
                if (primaryBankDetailResponse.data.success) {
                    NotifyUtils.addSuccess("Success", "You have successfully uploaded your bank details", NotificationDuration.Standard);
                } else {
                    this.viewModel.saveErrorOccured = true;
                }
            }

            if (this.viewModel.investorThirdPartyBankDetail && this.viewModel.debitOrderAuthorityUploaded && this.viewModel.investorThirdPartyBankDetail.isValid) {
                var thirdPartyBankDetailResponse = await this.viewModel.investorApiClient.updateInvestorBankDetail(this.viewModel.investorThirdPartyBankDetail.toJSObject());
                if (thirdPartyBankDetailResponse.data.success) {
                    NotifyUtils.addSuccess("Success", "You have successfully uploaded your bank details", NotificationDuration.Standard);
                } else {
                    this.viewModel.saveErrorOccured = true;
                }
            }

            if (!this.viewModel.saveErrorOccured) {
                this.props.onRegisterStateChange(RegistrationState.TaxDetails);
            }
        })
    }

    private checkIfValid() {
        if (this.viewModel.investorBankDetail.isValid && !this.viewModel.addThirdPartyDetails) {
            return false;
        } else if (this.viewModel.investorBankDetail.isValid && this.viewModel.investorThirdPartyBankDetail &&
            this.viewModel.investorThirdPartyBankDetail.isValid && this.viewModel.debitOrderAuthorityUploaded) {
            return false;
        }
        return true;
    }

    public render() {

        const viewModel = this.viewModel;
        const bankDetailMeta = this.viewModel.investorBankDetail.meta;
        const thirdPartyBankDetailMeta = this.viewModel.investorThirdPartyBankDetail?.meta;

        return (
            <div>
                <section>
                    <div className="register-bank-details">

                        <h4 className="mt-3">Your bank details</h4>
                        
                        <Neo.FormGroup 
                            bind={bankDetailMeta.bankID} 
                            select={{ itemSource: this.viewModel.bankList, onItemSelected: bank => BankDetailsComponentVM.setBranchCode(viewModel.investorBankDetail!, bank) }} />
                        <Neo.FormGroup bind={bankDetailMeta.bankAccountTypeID} select={{ itemSource: this.viewModel.bankAccountTypeList }} />
                        <Neo.FormGroup bind={bankDetailMeta.accountNo} label={"Account Number"} />
                        <Neo.FormGroup display={bankDetailMeta.branchCode} label={"Branch code"} />
                        <Neo.Checkbox bind={viewModel.meta.addThirdPartyDetails} label={"Would you like to add a 3rd party bank account for debit orders?"} />

                        {viewModel.investorThirdPartyBankDetail && thirdPartyBankDetailMeta &&
                            <div>
                                <h4 className="mt-3">Adding a 3rd party bank account for debit orders</h4>

                                <Neo.FormGroup bind={thirdPartyBankDetailMeta.thirdPartyFirstName} label={"Account holder first name(s)"} />
                                <Neo.FormGroup bind={thirdPartyBankDetailMeta.thirdPartySurname} label={"Account holder surname"} />
                                <Neo.FormGroup 
                                    bind={thirdPartyBankDetailMeta.bankID} 
                                    select={{ itemSource: this.viewModel.bankList, onItemSelected: bank => BankDetailsComponentVM.setBranchCode(viewModel.investorThirdPartyBankDetail!, bank) }} />
                                <Neo.FormGroup bind={thirdPartyBankDetailMeta.bankAccountTypeID} select={{ itemSource: this.viewModel.bankAccountTypeList }} />
                                <Neo.FormGroup bind={thirdPartyBankDetailMeta.accountNo} label={"Account Number"} />
                                <Neo.FormGroup display={thirdPartyBankDetailMeta.branchCode} label={"Branch code"} />
                                <Neo.FormGroup bind={thirdPartyBankDetailMeta.thirdPartyIDNo} label={"ID Number"} />

                                <div className="debit-order-authority">
                                    <h4 className="mt-3">Debit order authority</h4>
                                    
                                        <p>You will need to download, complete and upload the form below</p>
                                        <Neo.Loader task={this.viewModel.taskRunner}>
                                            <Neo.Button variant="link" className="download-order-authority" onClick={this.downloadDebitOrderAuthorityForm.bind(this)}>DOWNLOAD DEBIT ORDER AUTHORITY FORM</Neo.Button>
                                        </Neo.Loader>
                                        <p className="upload-completed-form">Upload completed debit order authority form</p>
                                        <Neo.FileContext
                                            uploadEndpoint={viewModel.documentApiClient.getDebitOrderAuthorityUploadUrl()}
                                            afterUpload={this.afterUpload.bind(this)}
                                            allowedExtensions={viewModel.allowedExtensions}
                                            taskRunnerLoadingText={"Uploading Proof of Address"}>
                                            <Neo.FileDropArea>
                                                <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                                <p className="upload-text">Drag your file here or browse to {!viewModel.debitOrderAuthorityUploaded ? "upload" : "update"}.</p>
                                                <p className="file-type-text">Jpeg or pdf</p>
                                                <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                            </Neo.FileDropArea>
                                        </Neo.FileContext>
                                </div>
                            </div>}

                        <div className="my-4">
                            <Neo.Button onClick={this.updateInvestorBankDetails.bind(this)} disabled={this.checkIfValid()} >Next Step</Neo.Button>
                        </div>
                    </div>
                </section>
            </div >
        );
    }
}