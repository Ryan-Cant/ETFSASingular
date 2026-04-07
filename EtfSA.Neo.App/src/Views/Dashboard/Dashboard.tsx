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
import caret from "../../assets/img/caret.svg";
import { EnumHelper, Misc, NumberUtils } from '@singularsystems/neo-core';
import AppPortfolioData from '../../Models/Portfolio/AppPortfolioData';
import { PortfolioBalance } from '../../Models/Portfolio/PortfolioBalance';
import ETLoader from '../../App/Components/ETLoader';
import ClickLink from '../../App/Components/ClickLink';
import BreadCrumb from '../../App/Components/BreadCrumb';
import ETPGrid from './Components/ETPGrid';
import InfoIcon from '../../App/Components/InfoIcon';
import PieChart from './Components/PieChart';
import StringConstants from '../../Services/StringConstants';
import WithdrawCash from '../Investor/Trades/WithdrawCash';
import Switch from "../Investor/Trades/Switch";
import DistributionGrid from './Components/DistributionGrid';
import ProductView from '../Investor/Trades/Product';
import PurchaseView from '../Investor/Trades/Purchase';
import { PortfolioType } from '../../Models/Portfolio/PortfolioType';
import DashboardLineChart from './Components/DashboardLineChart';

class DashboardParams {
    viewType = {};
    instrumentCode = {};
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

        if (this.viewParams.viewType.value === DashboardViewType.Withdrawal && this.viewParams.instrumentCode !== null) {
            this.viewModel.beginWithdraw(this.viewParams.instrumentCode.asString());
        } else if (this.viewParams.viewType.value === DashboardViewType.Switch && this.viewParams.instrumentCode !== null) {
            this.viewModel.beginSwitch(this.viewParams.instrumentCode.asString());
        } else if (this.viewModel.withdrawCashVM !== null) {
            this.viewModel.withdrawCashVM = null;
        }
    }

    public render() {
        const viewModel = this.viewModel,
            portfolioData = viewModel.investorService.portfolioData,
            portfolioBalance = viewModel.portfolioBalance,
            hasInvestments = !portfolioBalance || portfolioBalance.hasInvestments,
            isFicad = viewModel.investorInfo?.ficaVerified;

        return (
            <div>
                <div className="dashboard-header">
                    <InvestmentSelectionComponent />

                    {portfolioBalance &&
                        (
                            <div className="dashboard-top-right">
                                <InfoIcon className="mr-2" toolTip={"Internal Rate of Return (IRR).\nPlease see FAQs for more details."} />
                                <span className={"mr-2 fa " + (portfolioBalance.irr < 0 ? "fa-arrow-down text-negative" : "fa-arrow-up text-positive")} />
                                <span className="irr-value mr-3">
                                    {NumberUtils.format(Math.abs(portfolioBalance.irr / 100), Misc.NumberFormat.PercentDecimals)}
                                </span>
                                <Neo.Button disabled={!isFicad} tooltip={isFicad ? "" : StringConstants.notFicadTooltip} variant="info" onClick={() => this.navigation.navigateToView(ProductView)}>Invest</Neo.Button>
                            </div>
                        )
                    }
                </div>

                {portfolioData &&
                    <div>
                        {!hasInvestments &&
                            <div className="dashboard-invest-now">
                                <div>
                                    <img src={openBox} alt="Invest Now" />
                                </div>

                                <Neo.Button disabled={!isFicad} tooltip={isFicad ? "" : StringConstants.notFicadTooltip} className="mt-3" onClick={() => this.navigation.navigateToView(ProductView)}>Invest Now</Neo.Button>
                            </div>}

                        {hasInvestments &&
                            <>
                                {!viewModel.viewType && this.renderPortfolioSummary(portfolioData, portfolioBalance)}
                                {viewModel.viewType &&
                                    <>
                                        <div className="mt-3 mb-5">
                                            <BreadCrumb rootItem={{ label: "Home", link: "/" }} />
                                        </div>

                                        {viewModel.viewType === DashboardViewType.Withdrawal && viewModel.withdrawCashVM !== null &&
                                            <WithdrawCash viewModel={viewModel.withdrawCashVM} />
                                        }

                                        {viewModel.viewType === DashboardViewType.Switch && viewModel.switchVM !== null &&
                                            <Switch viewModel={viewModel.switchVM} />
                                        }

                                        {viewModel.viewType === DashboardViewType.Distributions &&
                                            <DistributionGrid viewModel={viewModel} />
                                        }
                                    </>}
                            </>}
                    </div>}
            </div>
        );
    }

    private GetCashCardLinks() {

        return (
            <>
                <ClickLink
                    className='text-start'
                    softDisable={!this.viewModel.canSwitchCash}
                    tooltip={this.viewModel.canSwitchCash ? "" : this.viewModel.disabledToolTip}
                    onClick={() => this.viewParams.setValues({ viewType: DashboardViewType.Switch, instrumentCode: this.viewModel.shareCashZAR })}>
                    Reinvest <img className="link-icon ms-1" src={caret} alt="" />
                </ClickLink>
                <ClickLink
                    className='text-start'
                    softDisable={!this.viewModel.canWithdrawCash}
                    tooltip={this.viewModel.canWithdrawCash ? "" : this.viewModel.disabledToolTip}
                    onClick={() => this.viewParams.setValues({ viewType: DashboardViewType.Withdrawal, instrumentCode: this.viewModel.shareCashZAR })}>
                    Withdraw <img className="link-icon ms-1" src={caret} alt="" />
                </ClickLink>
            </>
        );
    }

    private renderPortfolioSummary(data: AppPortfolioData, balance: PortfolioBalance | null) {

        const allocationByClass = data.assetAllocationByClass;
        const portfolioData = this.viewModel.investorService.portfolioData;

        return (
            <div className="mt-4">
                {/* Summary Cards */}
                <Neo.GridLayout md={2} xl={4} withGaps className="mb-4">

                    <Neo.Card title="ETPs" icon="fa-chart-bar" className="dashboard-stat-card"
                        footerContent={
                            <ClickLink onClick={() => this.viewModel.beginViewStatement(portfolioData?.portfolio.portfolioTypeID)}>
                                Download Statement <img className="link-icon ms-1" src={caret} alt="" />
                            </ClickLink>
                        }>
                        <div className="stat-icon"><img src={etpIcon} alt="ETPs" /></div>
                        {this.renderStatValue(balance?.availableBalance)}
                    </Neo.Card>

                    <Neo.Card title="Contributions" icon="fa-calendar" className="dashboard-stat-card"
                        footerContent={
                            balance?.portfolioTypeID === PortfolioType.TaxFree
                                ? <small className="text-muted">Tax Year: {this.formatCurrency(balance?.currentTaxYearContributions)}</small>
                                : undefined
                        }>
                        <div className="stat-icon"><img src={calendarIcon} alt="Contributions" /></div>
                        {this.renderStatValue(balance?.netContributions, "Total Contributions to Date")}
                    </Neo.Card>

                    <Neo.Card title="Cash" icon="fa-money-bill-wave" className="dashboard-stat-card"
                        footerContent={this.GetCashCardLinks()}>
                        <div className="stat-icon"><img src={cashIcon} alt="Cash" /></div>
                        {this.renderStatValue((balance?.cashAvailable ?? 0) + (balance?.cashReserved ?? 0))}
                    </Neo.Card>

                    <Neo.Card title="Total Value" icon="fa-wallet" className="dashboard-stat-card"
                        footerContent={
                            <ClickLink className='text-end' onClick={() => this.viewParams.viewType.value = DashboardViewType.Distributions}>
                                See Dividend and Fee Transactions <img className="link-icon ms-1" src={caret} alt="" />
                            </ClickLink>
                        }>
                        <div className="stat-icon"><img src={valueIcon} alt="Total value" /></div>
                        {this.renderStatValue(balance?.totalBalance)}
                    </Neo.Card>

                </Neo.GridLayout>

                {/* Holdings & Charts */}
                {balance && portfolioData &&
                    <>
                        <Neo.Card title="Holdings" icon="fa-th-list" className="mb-4">
                            <ETPGrid viewModel={this.viewModel} balance={balance}
                                onWithdraw={instrumentCode => this.viewParams.setValues({ viewType: DashboardViewType.Withdrawal, instrumentCode: instrumentCode })}
                                onSwitch={instrumentCode => this.viewParams.setValues({ viewType: DashboardViewType.Switch, instrumentCode: instrumentCode })}
                                onPurchase={instrumentCode => this.navigation.navigateToView(PurchaseView, { instrumentCode: instrumentCode })} />
                        </Neo.Card>

                        <Neo.GridLayout md={1} xl={2} withGaps>
                            <Neo.Card title="Performance" icon="fa-chart-line">
                                <DashboardLineChart data={portfolioData} />
                            </Neo.Card>
                            <Neo.Card title="Asset Allocation" icon="fa-chart-pie">
                                {allocationByClass
                                    ? <PieChart graphData={allocationByClass} animate />
                                    : <p className="text-muted">No allocation data available.</p>}
                            </Neo.Card>
                        </Neo.GridLayout>
                    </>
                }
            </div>
        );
    }

    private renderStatValue(value: number | undefined, label?: string) {
        return (
            <div className="stat-value">
                {label && <small className="text-muted">{label}</small>}
                {value === undefined && <ETLoader />}
                {value !== undefined &&
                    <div className="stat-amount">
                        {value === 0 ? "-" : NumberUtils.format(value, Misc.NumberFormat.CurrencyDecimals)}
                    </div>
                }
            </div>
        );
    }

    private formatCurrency(value: number | undefined) {
        if (value === undefined) { return "-"; }
        return NumberUtils.format(value, Misc.NumberFormat.CurrencyDecimals);
    }
}