import * as React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import InvestmentSelectionComponent from '../App/Components/InvestmentSelectionComponent';
import DashboardVM from './DashboardVM';
import openBox from '../assets/img/opened-white-box.svg';
import etpIcon from '../assets/img/et-ps-icon.svg';
import calendarIcon from '../assets/img/calendar-icon.svg';
import cashIcon from '../assets/img/cash-icon.svg';
import valueIcon from '../assets/img/total-value-icon.svg';
import { Misc, NumberUtils } from '@singularsystems/neo-core';
import HighchartsReact from 'highcharts-react-official';
import Highcharts from 'highcharts';
import AppPortfolioData from '../Models/Portfolio/AppPortfolioData';
import { PortfolioBalance } from '../Models/Portfolio/PortfolioBalance';
import { IValueByClass } from '../Models/Portfolio/ValueByClass';

@observer
export default class Dashboard extends Views.ViewBase<DashboardVM> {

    constructor(props: unknown) {
        super("", DashboardVM, props);
    }

    public render() {
        const viewModel = this.viewModel,
            portfolioData = viewModel.investorService.portfolioData,
            portfolioBalance = viewModel.portfolioBalance,
            hasInvestments = !portfolioBalance || portfolioBalance.hasInvestments;
            
        return (
            <div>
                <InvestmentSelectionComponent />
               
                {portfolioData &&
                    <div>
                        <Neo.Loader show={!portfolioBalance}>
                            {!hasInvestments && 
                                <div className="dashboard-invest-now">
                                    <div>
                                        <img src={openBox} alt="Invest Now" />
                                    </div>
                                    
                                    <Neo.Button className="mt-3">Invest Now</Neo.Button>
                                </div>}

                            {hasInvestments && this.renderPortfolioSummary(portfolioData, portfolioBalance)}
                        </Neo.Loader>
                    </div>}
            </div>
        )
    }

    private renderPortfolioSummary(data: AppPortfolioData, balance: PortfolioBalance | null) {

        const allocationByClass = data.assetAllocationByClass;

        return (
            <div className="mt-4">
                <div className="dashboard-value-summary">
                    <Neo.GridLayout md={2} lg={4} withGaps>
                        
                        {this.getValueSummary("ETPs", etpIcon, balance?.availableBalance)}
                        {this.getValueSummary("Total contributions to date", calendarIcon, balance?.netContributions)}
                        {this.getValueSummary("Cash", cashIcon, balance?.cashAvailable)}
                        {this.getValueSummary("Total value of investments", valueIcon, balance?.totalBalance)}
                    </Neo.GridLayout>
                </div>

                {balance &&
                    <div className="row mt-4">
                        <div className="col-md-6 col-lg-9">

                        </div>
                        <div className="col-md-6 col-lg-3">
                            {allocationByClass && 
                                <div className="content-box grey">
                                    <h4>Asset Allocation</h4>
                                    <HighchartsReact
                                        highcharts={Highcharts}
                                        options={this.getChartOptions(allocationByClass)} />
                                </div>}
                        </div>
                    </div>}
            </div>
        )
    }

    private getValueSummary(header: string, icon: string, value?: number) {
        return (
            <div className="content-box">
                <div className="header">
                    <small>{header}</small>
                    <img src={icon} alt={header} />
                </div>
                <div className="value">
                    {value === 0 || value === undefined ? "-" : NumberUtils.format(value, Misc.NumberFormat.CurrencyDecimals)}
                </div>
            </div>
        )
    }

    private getChartOptions(data: IValueByClass[]) {
        //const width = window.innerWidth > 1700 ? 600 : undefined;
        //const colors = StyleUtils.getGraphColors();
        const symbol = "R";

        return {
            chart: { type: "pie", backgroundColor: "#efefef" },
            plotOptions: { pie: { innerSize: "70%", borderWidth: 0 }},
            title: { text: undefined },
            series: [{
                tooltip: { valueDecimals: 0, pointFormat: "<b>" + symbol + "{point.y}</b>" },
                type: "pie",
                name: "Value",
                data: data.map(c => [c.assetClass, c.value]),
                colors: ["#fa6464", "#fb996d", "#2e3643", "#FFC800", "#1FD0A3", "#369AFE", "#6863FB"],
                showInLegend: true,
                dataLabels: [{ enabled: true, format: symbol + "{y:,.0f}", style: { fontSize: "10px", textOutline: false } },]
            }]
        } as Highcharts.Options;
    }
}