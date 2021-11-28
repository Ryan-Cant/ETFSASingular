import { Neo } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import React from 'react';
import { MaintenanceDocumentType } from '../../../Models/Base/Enums/MaintenanceDocumentType';
import InvestorBankDetail from '../../../Models/Base/InvestorBankDetail';
import { AppService, Types } from '../../../Services/AppService';
import DocumentHandler from '../../../Services/DocumentHandler';

interface IBankAccountDetailsProps {
    bankAccount: InvestorBankDetail;
    readOnly?: boolean;
}

export default class BankAccountDetails extends React.Component<IBankAccountDetailsProps> {

    private appDataCache = AppService.get(Types.Services.AppDataCache);

    public render() {
        const { bankAccount, readOnly } = this.props;

        return (
            <div>
                <Neo.FormGroup 
                    bind={bankAccount.meta.bankID} 
                    readOnly={readOnly}
                    select={{ itemSource: this.appDataCache.banks, onItemSelected: bank => bankAccount.setBranchCode(bank) }} />
                <Neo.FormGroup bind={bankAccount.meta.bankAccountTypeID} readOnly={readOnly} select={{ itemSource: this.appDataCache.bankAccountTypes }} />
                <Neo.FormGroup bind={bankAccount.meta.accountNo} readOnly={readOnly} label={"Account Number"} />
                <Neo.FormGroup display={bankAccount.meta.branchCode} label={"Branch code"} />
            </div>
        )
    }
}

@observer
export class ThirdPartyBankAccountDetails extends React.Component<IBankAccountDetailsProps> {

    private downloadTask = AppService.get(Types.Neo.TaskRunner);
    private documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient);

    private async downloadDebitOrderAuthorityForm() {
        const response = await this.downloadTask.waitFor(this.documentApiClient.fetchMaintenanceDocument(MaintenanceDocumentType.DebitOrderAuthority))
        DocumentHandler.convertAndDownloadDocument(response, true);
    }

    public render() {
        const { bankAccount, readOnly } = this.props;

        return (
            <div>
                <Neo.FormGroup bind={bankAccount.meta.accountName} readOnly={readOnly} label={"Account holder name"} />

                <BankAccountDetails bankAccount={bankAccount} />
                
                <Neo.FormGroup bind={bankAccount.meta.thirdPartyIDNo} label={"ID Number"} />

                {!readOnly && 
                    <div className="debit-order-authority">
                        <h4 className="mt-3">Debit order authority</h4>
                        
                            <p>You will need to download, complete and upload the form below</p>
                            
                            <Neo.Button task={this.downloadTask} variant="link" className="download-order-authority" onClick={() => this.downloadDebitOrderAuthorityForm()}>DOWNLOAD DEBIT ORDER AUTHORITY FORM</Neo.Button>
                            
                            <p className="upload-completed-form">Upload completed debit order authority form</p>
                            <Neo.FileContext
                                uploadEndpoint={this.documentApiClient.getInvestorDocumentUploadUrl()}
                                afterUpload={docId => bankAccount.documentID = docId}
                                allowedExtensions={this.documentApiClient.allowedInvestorDocumentExtensions}
                                taskRunnerLoadingText={"Uploading Proof of Address"}>
                                <Neo.FileDropArea>
                                    <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                    <p className="upload-text">Drag your file here or browse to {!bankAccount.documentID ? "upload" : "update"}.</p>
                                    <p className="file-type-text">Jpeg or pdf</p>
                                    <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                </Neo.FileDropArea>
                            </Neo.FileContext>
                    </div>}
            </div>
        )
    }
}