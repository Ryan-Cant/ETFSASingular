import { Neo } from '@singularsystems/neo-react';
import React from 'react';
import InvestorBankDetail from '../../../Models/Base/InvestorBankDetail';
import { AppService, Types } from '../../../Services/AppService';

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