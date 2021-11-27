import { Neo } from '@singularsystems/neo-react';
import React from 'react';
import StatusImage from '../../../App/Components/StatusImage';
import UpdateIdentityCommand from '../../../Models/Investors/UpdateIdentityCommand';
import AccountInformationVM from '../../InformationPanel/AccountInformationVM';
import IdentityDetails from '../../Investor/Components/IdentityDetails';

interface IAccountIdentityInfoProps {
    viewModel: AccountInformationVM;
}

export default class AccountIdentityInfo extends React.Component<IAccountIdentityInfoProps> {

    public render() {
        const viewModel = this.props.viewModel,
            investor = viewModel.investor!;

        return (
            <div>
                <div className="info-panel-status-header">
                    <h4>ID</h4>
                    <StatusImage status={investor.investorFICAStatusIdentity} />
                </div>
                
                <div className="mt-3">
                    <Neo.FormGroup label="Number" display={investor.meta.idNo} />
                </div>

                <Neo.Button className="mt-3" onClick={() => { viewModel.beginEditIdentity(); }}>Change</Neo.Button>

            </div>
        )
    }
}

export class AccountIdentityEditModal extends React.Component<IAccountIdentityInfoProps> {

    public render() {
        const viewModel = this.props.viewModel;

        return (
            <Neo.Modal title="ID" bindModel={viewModel.meta.editIdentity}
                size="lg"
                closeButton={false}
                acceptButton={{ text: "Submit", onClick: () => viewModel.saveIdentity()}}>
                {(command: UpdateIdentityCommand) => (
                    <IdentityDetails command={command} />
                )}
            </Neo.Modal>)
    }
}