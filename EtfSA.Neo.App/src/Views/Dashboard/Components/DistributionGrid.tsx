import React from 'react';
import { NeoGrid } from '@singularsystems/neo-react';
import DashboardVM from '../DashboardVM';
import AppPortfolioData from '../../../Models/Portfolio/AppPortfolioData';
import { PortfolioBalance } from '../../../Models/Portfolio/PortfolioBalance';
import { observer } from 'mobx-react';

interface IDistributionGridComponentProps {
    viewModel: DashboardVM;
    data: AppPortfolioData;
    balance: PortfolioBalance;
}

@observer
export default class DistributionGrid extends React.Component<IDistributionGridComponentProps> {

    public render() {
        const { viewModel, balance } = this.props;

        return (
            <div>
                <div className="grid-container">
                    <NeoGrid.Grid items={balance.instruments}>
                        {(item, meta) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column width={48} hideBelow="md">
                                    <img src={viewModel.documentApiClient.getInstrumentProviderImageUrl(item.instrumentProviderId!)} alt="logo" style={{ width: 32 }} />
                                </NeoGrid.Column>
                                <NeoGrid.Column label="Settlement Date" display={meta.instrument} className="color-highlight" />
                                <NeoGrid.Column label="Transaction Number" display={meta.unitsTotal} numProps={{ formatString: "#,##0.##"}} />
                                <NeoGrid.Column label="Transaction Type" display={meta.price} numProps={{currencySymbol: "R"}} hideBelow="md" />
                                <NeoGrid.Column label="Instrument Code" display={meta.valuePending} numProps={{formatString: "R#,##0;(R#,##0)", zeroText: "-"}} className="color-alt" hideBelow="md" />
                                <NeoGrid.Column label="Instrument" display={meta.valueInclPending} numProps={{currencySymbol: "R", zeroText: "-"}} className="color-alt" hideBelow="md" />
                                <NeoGrid.Column label="Amount (R)" display={meta.valueAvailable} numProps={{ formatString: "R#,##0", zeroText: "-" }} className="color-alt" />
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </div>
            </div>
        )
    } 
}