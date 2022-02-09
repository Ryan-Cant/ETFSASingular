import * as React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import InvestmentSelectionComponent from './Components/InvestmentSelectionComponent';
import DashboardVM, { DashboardViewType } from './DashboardVM';
import openBox from '../../assets/img/opened-white-box.svg';
import etpIcon from '../../assets/img/et-ps-icon.svg';
import calendarIcon from '../../assets/img/calendar-icon.svg';
import cashIcon from '../../assets/img/cash-icon.svg';
import valueIcon from '../../assets/img/total-value-icon.svg';
import { EnumHelper, Misc, NumberUtils } from '@singularsystems/neo-core';
import HighchartsReact from 'highcharts-react-official';
import Highcharts from 'highcharts';
import AppPortfolioData from '../../Models/Portfolio/AppPortfolioData';
import { PortfolioBalance } from '../../Models/Portfolio/PortfolioBalance';
import { IValueByClass } from '../../Models/Portfolio/ValueByClass';
import ETLoader from '../../App/Components/ETLoader';
import ClickLink from '../../App/Components/ClickLink';
import BreadCrumb from '../../App/Components/BreadCrumb';
import LineChart from './Components/LineChart';
import { chartColors } from './Components/ChartColors';
import ETPGrid from './Components/ETPGrid';
import InfoIcon from '../../App/Components/InfoIcon';

class DashboardParams {
    viewType = {}
}

@observer
export default class Dashboard extends Views.ViewBase<DashboardVM, DashboardParams> {
    static params = new DashboardParams();

    constructor(props: unknown) {
        super("", DashboardVM, props);
    }

    viewParamsUpdated() {
        this.viewModel.viewType = this.viewParams.viewType.value as DashboardViewType;
        this.viewParams.viewType.description = this.viewModel.viewType ? EnumHelper.getItemMetadata(DashboardViewType, this.viewModel.viewType).display : "";
    }

    public render() {
        const viewModel = this.viewModel,
            portfolioData = viewModel.investorService.portfolioData,
            portfolioBalance = viewModel.portfolioBalance,
            hasInvestments = !portfolioBalance || portfolioBalance.hasInvestments;
            
        return (
            <div>
                <div className="dashboard-header">
                    <InvestmentSelectionComponent />
                
                    {portfolioBalance && 
                        <div className="dashboard-top-right">
                            <InfoIcon className="mr-2" toolTip={"Internal Rate of Return (IRR).\nPlease see FAQs for more details."} />
                            <span className={"mr-2 fa " + (portfolioBalance.irr < 0 ? "fa-arrow-down text-negative" : "fa-arrow-up text-positive")} />
                            <span className="irr-value mr-3">
                                {NumberUtils.format(Math.abs(portfolioBalance.irr/100), Misc.NumberFormat.PercentDecimals)}
                            </span>
                            <Neo.Button variant="info" onClick={() => viewModel.beginInvest()}>Invest</Neo.Button>
                        </div>}
                    
                </div>
                
               
                {portfolioData &&
                    <div>
                        
                            {!hasInvestments && 
                                <div className="dashboard-invest-now">
                                    <div>
                                        <img src={openBox} alt="Invest Now" />
                                    </div>
                                    
                                    <Neo.Button className="mt-3" onClick={() => viewModel.beginInvest()}>Invest Now</Neo.Button>
                                </div>}

                            {hasInvestments && 
                            <>
                                {!viewModel.viewType && this.renderPortfolioSummary(portfolioData, portfolioBalance)}
                                {viewModel.viewType &&
                                <>
                                    <div className="mt-3 mb-5">
                                        <BreadCrumb rootItem={{label: "Home", link: "/"}} />
                                    </div>

                                    {!portfolioBalance && <ETLoader />}

                                    {portfolioBalance &&
                                        <>
                                            {viewModel.viewType === DashboardViewType.ETPs && 
                                                <ETPGrid viewModel={viewModel} data={portfolioData} balance={portfolioBalance} />}
                                        </>}
                                </>}
                                
                            </>}
                        
                    </div>}
            </div>
        )
    }

    private renderPortfolioSummary(data: AppPortfolioData, balance: PortfolioBalance | null) {

        const allocationByClass = data.assetAllocationByClass;

        return (
            <div className="mt-4">
                <div className="dashboard-value-summary">
                    <Neo.GridLayout md={2} xl={4} withGaps>
                        
                        {this.getValueSummary("ETPs", etpIcon, balance?.availableBalance, <ClickLink onClick={() => this.viewParams.viewType.value = DashboardViewType.ETPs}>SEE ALL ETPs</ClickLink>)}
                        {this.getValueSummary("Total contributions to date", calendarIcon, balance?.netContributions)}
                        {this.getValueSummary("Cash", cashIcon, balance?.cashAvailable)}
                        {this.getValueSummary("Total value of investments", valueIcon, balance?.totalBalance)}
                    </Neo.GridLayout>
                </div>

                {balance &&
                    <div className="row mt-5">
                        <div className="col-md-6 col-xl-9">
                            <LineChart data={data} />
                        </div>
                        <div className="col-md-6 col-xl-3">
                            {allocationByClass && 
                                <div className="content-box grey">
                                    <h4>Asset Allocation</h4>
                                    <HighchartsReact
                                        highcharts={Highcharts}
                                        options={this.getPieChartOptions(allocationByClass)} />
                                </div>}
                        </div>
                    </div>}
            </div>
        )
    }

    private getValueSummary(header: string, icon: string, value?: number, link?: JSX.Element) {
        return (
            <div className="content-box">
                <div className="header">
                    <small>{header}</small>
                    <img src={icon} alt={header} />
                </div>
                <div className="value">
                    {value === undefined && <ETLoader />}
                    {value !== undefined &&
                        <>
                            {value === 0 ? "-" : NumberUtils.format(value, Misc.NumberFormat.CurrencyDecimals)}
                        </>}
                </div>
                {link && 
                    <div className="text-right mt-2">
                        {link}
                    </div>}
            </div>
        )
    }
    private hasAnimated = false;

    private getPieChartOptions(data: IValueByClass[]) {
        const symbol = "R";

        const canAnimate = !this.hasAnimated;
        this.hasAnimated = true;

        return {
            chart: { type: "pie", backgroundColor: "#efefef" },
            plotOptions: { pie: { innerSize: "70%", borderWidth: 0 }},
            title: { text: undefined },
            series: [{
                animation: canAnimate,
                tooltip: { valueDecimals: 0, pointFormat: "<b>" + symbol + "{point.y}</b>" },
                type: "pie",
                name: "Value",
                data: data.map(c => [c.assetClass, c.value]),
                colors: chartColors,
                showInLegend: true,
                dataLabels: [{ enabled: true, format: symbol + "{y:,.0f}", style: { fontSize: "10px", textOutline: false } },]
            }],
            credits: { enabled: false }
        } as Highcharts.Options;
    }
}