import { Neo } from '@singularsystems/neo-react';
import React from 'react';
import StatusImage from '../../../App/Components/StatusImage';
import Investor from '../../../Models/Registration/Investor';
import { AppService, Types } from '../../../Services/AppService';

interface IAccountIdentityInfoProps {
    investor: Investor;
}

export default class AccountAddressInfo extends React.Component<IAccountIdentityInfoProps> {

    private appDataCache = AppService.get(Types.Services.AppDataCache);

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
                    <a href="/" onClick={e => { e.preventDefault() }}>Download proof <i className="fa fa-download" /></a>
                </div>
                
                <Neo.Button className="mt-3">Change</Neo.Button>

            </div>
        )
    }
}