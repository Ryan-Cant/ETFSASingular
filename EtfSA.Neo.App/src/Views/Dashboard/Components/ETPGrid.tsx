import React from 'react';
import { Neo, NeoGrid } from '@singularsystems/neo-react';
import DashboardVM from '../DashboardVM';
import AppPortfolioData from '../../../Models/Portfolio/AppPortfolioData';
import { PortfolioBalance, PortfolioInstrumentBalance } from '../../../Models/Portfolio/PortfolioBalance';
import { IGraphData } from '../../../Models/Portfolio/GraphData';
import LineChart from './LineChart';
import { observer } from 'mobx-react';
import StringConstants from '../../../Services/StringConstants';

interface IETPGridComponentProps {
    viewModel: DashboardVM;
    data: AppPortfolioData;
    balance: PortfolioBalance;
}

@observer
export default class ETPGrid extends React.Component<IETPGridComponentProps> {

    public render() {
        const { viewModel, data, balance } = this.props;
        const isFicad = viewModel.investorInfo?.ficaVerified;

        return (
            <div>
                <div className="grid-container">
                    <NeoGrid.Grid items={balance.instruments}>
                        {(item, meta) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column width={48} hideBelow="md">
                                    <img src={viewModel.documentApiClient.getInstrumentProviderImageUrl(item.instrumentProviderId!)} alt="logo" style={{ width: 32 }} />
                                </NeoGrid.Column>
                                <NeoGrid.Column label="ETP Name" display={meta.instrument} className="color-highlight" />
                                <NeoGrid.Column label="Units" display={meta.unitsTotal} numProps={{ formatString: "#,##0.##"}} />
                                <NeoGrid.Column label="Share Price" display={meta.price} numProps={{currencySymbol: "R"}} hideBelow="md" />
                                <NeoGrid.Column label="Value (R)" display={meta.valueInclPending} numProps={{currencySymbol: "R"}} className="color-alt" />
                                <NeoGrid.Column alignment="center" hideBelow="lg">
                                    <div className={"available-box" + (item.valuePending > 0 ? " pending" : "")}>{item.valuePending ? "Pending" : "Available"}</div>
                                </NeoGrid.Column>
                                <NeoGrid.Column alignment="center" hideBelow="lg">
                                    <Neo.Button isOutline onClick={() => viewModel.showInstrumentGraphData(data, item.instrumentCode)}>View Graph</Neo.Button>
                                </NeoGrid.Column>
                                <NeoGrid.ButtonColumn>
                                    <Neo.Button isOutline disabled={!isFicad} tooltip={isFicad ? "" : StringConstants.notFicadTooltip} menuItems={[
                                        {text: "Withdraw", onClick: () => this.withdraw(item)}, 
                                        {text: "Switch", onClick: () => this.switch(item)}]}>Transact</Neo.Button>
                                </NeoGrid.ButtonColumn>
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </div>

                <Neo.Modal 
                    title={viewModel.instrumentGraphData?.title ?? ""} 
                    bindModel={viewModel.meta.instrumentGraphData}
                    closeButton={false}
                    size="lg">
                    {(graphData: IGraphData) => (
                        <div>
                            <LineChart data={data} graphData={graphData} suppressSeriesOptions />
                        </div>
                    )}
                </Neo.Modal>
            </div>
        )
    }

    private withdraw(item: PortfolioInstrumentBalance) {

        this.props.viewModel.oldSiteIntegration.redirect("sell/" + item.instrumentCode);
    }

    private switch(item: PortfolioInstrumentBalance) {

        this.props.viewModel.oldSiteIntegration.redirect("sell/" + item.instrumentCode);
    }
}