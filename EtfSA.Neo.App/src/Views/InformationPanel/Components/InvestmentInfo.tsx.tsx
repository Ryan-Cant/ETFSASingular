import React from 'react';
import { observer } from 'mobx-react';
import InvestmentInfoVM from './InvestmentInfoVM';
import { Neo } from '@singularsystems/neo-react';
import ClickLink from '../../../App/Components/ClickLink';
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
                <h4>{viewModel.portfolio.portfolioType} Investment</h4>

                <div className="my-4">
                    <strong>Dividends</strong>
                    <Neo.FormGroup 
                        className="mt-1" 
                        bind={viewModel.portfolio.meta.reinvestDividends} 
                        label="I would like to have my dividends reinvested."
                        onChange={() => ModalUtils.showYesNoDismissible("Change", "Are you sure?")} />
                </div>
                

                <div className="mt-4">
                    <strong>Debit Orders</strong>

                    <div className="mt-1">
                        <div>You have no debit orders on your {viewModel.portfolio.portfolioType.toLowerCase()} investment.</div>
                        <ClickLink className="mt-2" onClick={() => {}}>Manage debit orders</ClickLink>
                    </div>
                    
                </div>
                

                {/* <Neo.Button onClick={() => ModalUtils.showYesNoDismissible("Really?", "Are you sure?")}>Test</Neo.Button> */}
            </div>
        );
    }
}