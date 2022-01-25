import React from 'react';
import { observer } from 'mobx-react';
import InvestmentInfoVM from './InvestmentInfoVM';
import { Neo } from '@singularsystems/neo-react';
import ClickLink from '../../../App/Components/ClickLink';
import { ModalUtils } from '@singularsystems/neo-core';
import { InfoPanelColumn } from '../../../App/Components/InfoPanel';

interface IInvestmentInfoProps {
    viewModel: InvestmentInfoVM;
}

@observer
export default class InvestmentInfo extends React.Component<IInvestmentInfoProps> {

    public render() {
        const viewModel = this.props.viewModel;

        return (
            <>
                <InfoPanelColumn name="InvestmentDetails" backToText="Investment" renderBackLink>
                    <Neo.Loader task={viewModel.taskRunner}>
                        <h4>{viewModel.portfolio.portfolioType} Investment</h4>

                        <div className="my-4">
                            <strong>Dividends</strong>
                            <Neo.FormGroup 
                                className="mt-1" 
                                bind={viewModel.portfolio.meta.pendingReinvestDividends} 
                                label="I would like to have my dividends reinvested."
                                onChange={() => this.beginChangeReinvestDividends()} />
                        </div>
                        

                        <div className="mt-4">
                            <strong>Debit Orders</strong>

                            <div className="mt-1">
                                {viewModel.portfolio.debitOrderAmount}
                                <div>You have no debit orders on your {viewModel.portfolio.portfolioType.toLowerCase()} investment.</div>
                                <ClickLink className="mt-2" onClick={() => viewModel.panelController.forward("DebitOrders")}>Manage debit orders</ClickLink>
                            </div>
                            
                        </div>
                    </Neo.Loader>
                </InfoPanelColumn>

                <InfoPanelColumn name="DebitOrders" renderBackLink>

                </InfoPanelColumn>
            </>
            
        );
    }

    private beginChangeReinvestDividends() {
        const viewModel = this.props.viewModel,
            portfolio = viewModel.portfolio;

        const prompt = portfolio.pendingReinvestDividends ? 
            `Change ${portfolio.portfolioType} investment to reinvest dividends?` :
            `Change ${portfolio.portfolioType} investment to payout dividends?`;

        ModalUtils.showModal(
            portfolio.portfolioType + " Investment", 
            prompt,
            { 
                acceptButton: { text: "Yes", onClick: () => viewModel.updateReInvestDividends() },
                closeButton: { text: "No", onClick: () => portfolio.pendingReinvestDividends = portfolio.reinvestDividends }
            });
    }
}