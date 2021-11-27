import { FileUtils } from '@singularsystems/neo-core';
import { Neo } from '@singularsystems/neo-react';
import React from 'react';
import ClickLink from '../../../App/Components/ClickLink';
import StatusImage from '../../../App/Components/StatusImage';
import { DocumentType } from '../../../Models/Enums/DocumentType';
import Investor from '../../../Models/Registration/Investor';
import { AppService, Types } from '../../../Services/AppService';

interface IAccountIdentityInfoProps {
    investor: Investor;
}

export default class AccountAddressInfo extends React.Component<IAccountIdentityInfoProps> {

    private appDataCache = AppService.get(Types.Services.AppDataCache);
    private documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient);

    private downloadTask = AppService.get(Types.Neo.TaskRunner);

    private async downloadProofOfAddress() {
        const response = await this.downloadTask.waitFor(this.documentApiClient.getInvestorDocument(DocumentType.ProofOfAddress));
        FileUtils.showSaveFile(response);
    }

    public render() {
        const investor = this.props.investor;

        return (
            <div>
                <div className="info-panel-status-header">
                    <h4>Proof of Residence</h4>
                    <StatusImage status={investor.investorFICAStatusAddress} />
                </div>
                
                <div className="mt-3">
                    <Neo.FormGroup display={investor.meta.addressLine1} label={"Building or complex"} />
                    <Neo.FormGroup display={investor.meta.addressLine2} label={"Street address 1"} />
                    <Neo.FormGroup display={investor.meta.addressLine3} label={"Street address 2"} />
                    <Neo.FormGroup display={investor.meta.suburb} />
                    <Neo.FormGroup display={investor.meta.city} />
                    <Neo.FormGroup display={investor.meta.provinceID} select={{ itemSource: this.appDataCache.provinces }} />
                    <Neo.FormGroup display={investor.meta.postalCode} maxLength={10} />
                </div>

                <div>
                    <ClickLink onClick={e => this.downloadProofOfAddress()}>Download proof <i className="fa fa-download" /></ClickLink>
                </div>
                
                <Neo.Button className="mt-3">Change</Neo.Button>

            </div>
        )
    }
}