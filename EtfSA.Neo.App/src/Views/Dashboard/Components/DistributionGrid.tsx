import React from 'react';
import { NeoGrid } from '@singularsystems/neo-react';
import DashboardVM from '../DashboardVM';
import { observer } from 'mobx-react';

interface IDistributionGridComponentProps {
    viewModel: DashboardVM;
}

@observer
export default class DistributionGrid extends React.Component<IDistributionGridComponentProps> {

    public render() {
        const { viewModel } = this.props;

        return (
            <div>
                <div className="grid-container">
                    <NeoGrid.Grid items={viewModel.distributions}>
                        {(item, meta) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column label="Policy Number" display={meta.policyNo} className="color-highlight" />
                                <NeoGrid.Column label="Transaction Type" display={meta.transactionType} />
                                <NeoGrid.Column label="Settlement Date" display={meta.settlementDate} />
                                <NeoGrid.Column label="Instrument" display={meta.instrumentName} numProps={{formatString: "R#,##0;(R#,##0)", zeroText: "-"}} className="color-alt" hideBelow="md" />
                                <NeoGrid.Column label="Instrument Code" display={meta.instrumentCode} numProps={{currencySymbol: "R", zeroText: "-"}} className="color-alt" hideBelow="md" />
                                <NeoGrid.Column label="Amount (R)" display={meta.amount} numProps={{ formatString: "R#,##0", zeroText: "-" }} className="color-alt" />
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                <div className='grid-footer-text'>Note: Financial transactions are limited to the last 5 years</div>
                </div>
            </div>
        )
    } 
}