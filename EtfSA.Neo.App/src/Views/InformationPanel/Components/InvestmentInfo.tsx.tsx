import React from 'react';
import { observer } from 'mobx-react';
import InvestmentInfoVM from './InvestmentInfoVM';
import { Neo, NeoGrid } from '@singularsystems/neo-react';
import ClickLink from '../../../App/Components/ClickLink';
import { Misc, ModalUtils, NumberUtils } from '@singularsystems/neo-core';
import { InfoPanelColumn } from '../../../App/Components/InfoPanel';
import InvestorLinkedPortfolioLookup from '../../../Models/Investors/InvestorLinkedPortfolioLookup';
import { DebitOrderDays, RecurringTradeRequest, RecurringTradeRequestPost } from '../../../Models/Base/RecurringTradeRequest';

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
                                {!viewModel.portfolio.debitOrderAmount &&
                                    <div>You have no debit orders on your {viewModel.portfolio.portfolioType.toLowerCase()} investment.</div>}

                                {viewModel.portfolio.debitOrderAmount &&
                                    <div>
                                        <p>Total monthly debit order amount: {NumberUtils.format(viewModel.portfolio.debitOrderAmount, Misc.NumberFormat.CurrencyDecimals)}</p>

                                        <ClickLink className="mt-2" onClick={() => viewModel.manageDebitOrders()}>Manage debit orders</ClickLink>
                                    </div>}
                            </div>
                            
                        </div>
                    </Neo.Loader>
                </InfoPanelColumn>

                <InfoPanelColumn name="DebitOrders" renderBackLink backToText="Debit Orders">
                    <Neo.Loader task={viewModel.taskRunner}>
                        <h4>{viewModel.portfolio.portfolioType} Investment Debit Orders</h4>

                        {viewModel.debitOrderDetails && this.renderManageDebitOrders(viewModel.debitOrderDetails)}
                    </Neo.Loader>
                </InfoPanelColumn>

                <InfoPanelColumn name="EditDebitOrder" renderBackLink>
                    <Neo.Loader task={viewModel.taskRunner}>
                        {viewModel.editingDebitOrder && this.renderEditDebitOrder(viewModel.editingDebitOrder)}
                    </Neo.Loader>
                </InfoPanelColumn>
            </>
        );
    }

    private renderManageDebitOrders(debitOrderDetails: InvestorLinkedPortfolioLookup) {
        const viewModel = this.props.viewModel;

        return (
            <div className="mt-3">
                <div>
                    <Neo.FormGroupInline 
                        bind={debitOrderDetails.meta.debitOrderDay} 
                        select={{ itemSource: viewModel.appDataCache.debitOrderDays, displayMember: "display", onItemSelected: day => this.beginChangeDebitOrderDay(debitOrderDetails, day) }} />
                </div>
                <NeoGrid.Grid items={debitOrderDetails.debitOrderList}>
                    {(item, meta) => (
                        <NeoGrid.Row showInHeader={false}>
                            <NeoGrid.Column display={meta.instrumentName} />
                            <NeoGrid.Column display={meta.amount} numProps={{ currencySymbol: "R" }} />
                            <NeoGrid.ButtonColumn
                                editButton={{ size: "sm", onClick: () => viewModel.editDebitOrder(item) }}
                                deleteButton={{ size: "sm", onClick: () => this.beginCancelDebitOrder(item) }}>
                                
                            </NeoGrid.ButtonColumn>
                        </NeoGrid.Row>
                    )}
                </NeoGrid.Grid>
            </div>)
    }

    private renderEditDebitOrder(debitOrder: RecurringTradeRequestPost) {
        const viewModel = this.props.viewModel;

        return (
            <div>
                {!debitOrder.hasSentOtp &&
                    <Neo.Form model={debitOrder} onSubmit={() => viewModel.confirmChangeDebitOrder()}>
                        <Neo.FormGroup label="Amount to Invest" bind={debitOrder.meta.amount} prependText="R" />

                        <Neo.FormGroup display={debitOrder.fees.meta.brokerage} />
                        <Neo.FormGroup display={debitOrder.fees.meta.strateFee} label="STRATE" />
                        <Neo.FormGroup display={debitOrder.fees.meta.vat} />
                        <Neo.FormGroup display={debitOrder.fees.meta.totalFees} />

                        <div className="space-between">
                            <Neo.Button variant="light" onClick={() => viewModel.panelController.back()}>Cancel</Neo.Button>
                            <Neo.Button isSubmit disabled={!debitOrder.isDirty}>Submit</Neo.Button>
                        </div>
                    </Neo.Form>}

                {debitOrder.hasSentOtp &&
                    <Neo.Form model={debitOrder} onSubmit={() => viewModel.submitChangeDebitOrder()}>
                        <p>
                            You have been sent a one time pin. Please enter it below in order to change your debit order.
                        </p>
                        <Neo.FormGroup bind={debitOrder.meta.otp} label="One time pin" />

                        <Neo.Button isSubmit>Submit</Neo.Button>
                    </Neo.Form>}
            </div>
        )
    }

    private async beginChangeReinvestDividends() {
        const viewModel = this.props.viewModel,
            portfolio = viewModel.portfolio;

        const prompt = portfolio.pendingReinvestDividends ? 
            `Change ${portfolio.portfolioType} investment to reinvest dividends?` :
            `Change ${portfolio.portfolioType} investment to payout dividends?`;

        const result = await ModalUtils.showYesNoDismissible(portfolio.portfolioType + " Investment", prompt);

        if (result === Misc.ModalResult.Yes) {
            viewModel.updateReInvestDividends();
        } else {
            portfolio.pendingReinvestDividends = portfolio.reinvestDividends;
        }
    }

    private async beginChangeDebitOrderDay(debitOrder: InvestorLinkedPortfolioLookup, day?: DebitOrderDays) {
        if (day) {
            const viewModel = this.props.viewModel,
            portfolio = viewModel.portfolio;

            const result = await ModalUtils.showYesNoDismissible(
                portfolio.portfolioType + " Investment",
                `Change debit order date to ${day.display}?`);

            if (result === Misc.ModalResult.Yes) {
                viewModel.changeDebitOrderDay(day.dayOfMonth);
            } else {
                debitOrder.debitOrderDay = portfolio.debitOrderDay;
            }
        }
    }

    private beginCancelDebitOrder(debitOrder: RecurringTradeRequest) {
        
        ModalUtils.showYesNoDismissible(
            "Cancel Debit Order", 
            `Are you sure you want to cancel the debit order for ${debitOrder.instrumentName}?`,
            () => this.props.viewModel.cancelDebitOrder(debitOrder));
    }
}