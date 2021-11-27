import { Neo } from '@singularsystems/neo-react';
import React from 'react';
import StatusImage from '../../../App/Components/StatusImage';
import Investor from '../../../Models/Registration/Investor';

interface IAccountIdentityInfoProps {
    investor: Investor;
}

export default class BankDetailsInfo extends React.Component<IAccountIdentityInfoProps> {

    public render() {
        const investor = this.props.investor;

        return (
            <div>
                <div className="info-panel-status-header">
                    <h4>Tax Details</h4>
                    <StatusImage status={investor.investorFICAStatusTaxNumber} />
                </div>
                
                <div className="mt-3">
                    <Neo.FormGroup label="Number" display={investor.meta.taxNumber} />
                </div>

                <Neo.Button className="mt-3">Add Foreign Tax Details</Neo.Button>

            </div>
        )
    }
}