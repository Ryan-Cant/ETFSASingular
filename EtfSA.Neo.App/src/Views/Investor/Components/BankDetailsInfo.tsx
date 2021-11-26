import { Neo } from '@singularsystems/neo-react';
import React from 'react';
import StatusImage from '../../../App/Components/StatusImage';
import InvestorBankDetail from '../../../Models/Base/InvestorBankDetail';
import { FicaStatus } from '../../../Models/Enums/FicaStatus';
import AccountInformationVM from './AccountInformationVM';
import BankAccountDetails from './BankAccountDetails';

interface IAccountIdentityInfoProps {
    viewModel: AccountInformationVM;
}

export default class BankDetailsInfo extends React.Component<IAccountIdentityInfoProps> {

    public render() {
        const viewModel = this.props.viewModel,
            investor = viewModel.investor!,
            bankDetails = investor.primaryBankDetails;

        return (
            <div>
                <div className="info-panel-status-header">
                    <h4>Bank Details</h4>
                    <StatusImage status={bankDetails?.ficaStatus ?? FicaStatus.NotSent} />
                </div>
                
                {bankDetails &&
                    <div className="mt-3">
                        <BankAccountDetails bankAccount={bankDetails} readOnly />
                    </div>}

                <Neo.Button className="mt-3" onClick={() => { viewModel.editBankDetail = new InvestorBankDetail(); viewModel.showAccountInformationPanel = false; }}>Change</Neo.Button>

            </div>
        )
    }
}

export class BankDetailsEditModal extends React.Component<IAccountIdentityInfoProps> {

    public render() {
        const viewModel = this.props.viewModel;
        
        return (
            <Neo.Modal title="New Bank Details" bindModel={viewModel.meta.editBankDetail} 
                closeButton={false}
                acceptButton={{ text: "Save Details", onClick: () => viewModel.saveBankDetail()}}>

                {(bankDetails: InvestorBankDetail) => (
                    <div>
                        <BankAccountDetails bankAccount={bankDetails} />
                    </div>
                )}
            </Neo.Modal>
        )
    }
    
}