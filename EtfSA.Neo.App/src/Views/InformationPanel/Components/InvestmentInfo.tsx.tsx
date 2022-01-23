import React from 'react';
import { observer } from 'mobx-react';
import InvestmentInfoVM from './InvestmentInfoVM';
import { Neo } from '@singularsystems/neo-react';
import { ModalUtils } from '@singularsystems/neo-core';

interface IInvestmentInfoProps {
    viewModel: InvestmentInfoVM;
}

@observer
export default class InvestmentInfo extends React.Component<IInvestmentInfoProps> {

    public render() {
        const viewModel = this.props.viewModel;

        return (
            <div>
                <h4>{viewModel.portfolio.portfolioType}</h4>

                <Neo.FormGroup display={viewModel.portfolio.meta.reinvestDividends} />

                <h5>Debit Orders</h5>

                <Neo.FormGroup display={viewModel.portfolio.meta.debitOrderAmount} />

                <Neo.Button onClick={() => ModalUtils.showYesNoDismissible("Really?", "Are you sure?")}>Test</Neo.Button>
            </div>
        );
    }
}