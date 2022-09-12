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
import AppPortfolioData from '../../Models/Portfolio/AppPortfolioData';
import { PortfolioBalance } from '../../Models/Portfolio/PortfolioBalance';
import ETLoader from '../../App/Components/ETLoader';
import ClickLink from '../../App/Components/ClickLink';
import BreadCrumb from '../../App/Components/BreadCrumb';
import LineChart from './Components/LineChart';
import ETPGrid from './Components/ETPGrid';
import InfoIcon from '../../App/Components/InfoIcon';
import PieChart from './Components/PieChart';
import StringConstants from '../../Services/StringConstants';
import WithdrawCash from '../Investor/Trades/WithdrawCash';
import { BreadCrumbItem } from '@singularsystems/neo-react/dist/Routing/BreadCrumbItem';
import Switch from "../Investor/Trades/Switch";
import DistributionGrid from './Components/DistributionGrid';
import Product from "../Investor/Trades/Product";

class DashboardParams {
    viewType = {}
    instrumentCode = {}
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
        } else if (this.viewParams.viewType.value === DashboardViewType.Products) {
            this.viewModel.fetchProducts()
        } else if (this.viewModel.withdrawCashVM !== null) {
            this.viewModel.withdrawCashVM = null;
        } else if (this.viewParams.viewType.value === DashboardViewType.Distributions) {
            this.viewModel.fetchDistributions()
        }
    }

    public getBreadCrumbList(): BreadCrumbItem[] {
        const breadcrumbList = super.getBreadCrumbList();

        if (this.viewParams.viewType.value && !(this.viewParams.viewType.value === DashboardViewType.ETPs || this.viewParams.viewType.value === DashboardViewType.Distributions || this.viewParams.viewType.value === DashboardViewType.Products)) {
                breadcrumbList.splice(1, 0, {
                    label: EnumHelper.getItemMetadata(DashboardViewType, DashboardViewType.ETPs).display,
                    link: `/${DashboardViewType.ETPs}`
                });
        }
        return breadcrumbList;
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
                    {this.viewModel.viewType !== DashboardViewType.Products && <InvestmentSelectionComponent />}
                
                    {portfolioBalance && 
                        (
                            this.viewModel.viewType !== DashboardViewType.Products 
                            ?   <div className="dashboard-top-right">
                                    <InfoIcon className="mr-2" toolTip={"Internal Rate of Return (IRR).\nPlease see FAQs for more details."} />
                                    <span className={"mr-2 fa " + (portfolioBalance.irr < 0 ? "fa-arrow-down text-negative" : "fa-arrow-up text-positive")} />
                                    <span className="irr-value mr-3">
                                        {NumberUtils.format(Math.abs(portfolioBalance.irr/100), Misc.NumberFormat.PercentDecimals)}
                                    </span>
                                    <Neo.Button disabled={!isFicad} tooltip={isFicad ? "" : StringConstants.notFicadTooltip} variant="info" onClick={() => this.viewParams.setValues({viewType: DashboardViewType.Products })}>Invest</Neo.Button>
                                </div>
                            :  <div className="dashboard-top-right">
                                    <Neo.Button variant="info" onClick={() => window.open(`${viewModel.researchPageUrl}`, "_blank") }>Research Page</Neo.Button>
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
                                
                                <Neo.Button disabled={!isFicad} tooltip={isFicad ? "" : StringConstants.notFicadTooltip} className="mt-3" onClick={() => this.viewParams.setValues({viewType: DashboardViewType.Products })}>Invest Now</Neo.Button>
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
                                                <ETPGrid viewModel={viewModel} data={portfolioData} balance={portfolioBalance} 
                                                onWithdraw={instrumentCode => this.viewParams.setValues({viewType: DashboardViewType.Withdrawal, instrumentCode: instrumentCode })}
                                                onSwitch={instrumentCode => this.viewParams.setValues({viewType: DashboardViewType.Switch, instrumentCode: instrumentCode })}/>}

                                            {viewModel.viewType === DashboardViewType.Withdrawal && viewModel.withdrawCashVM !== null &&
                                                <WithdrawCash viewModel={viewModel.withdrawCashVM}/>
                                            }

                                            {viewModel.viewType === DashboardViewType.Switch && viewModel.switchVM !== null &&
                                                <Switch viewModel={viewModel.switchVM}/>
                                            }

                                            {viewModel.viewType === DashboardViewType.Distributions && 
                                                <DistributionGrid viewModel={viewModel}/>}

                                            {viewModel.viewType === DashboardViewType.Products && viewModel.productsVM !== null &&
                                                <Product viewModel={viewModel.productsVM} />
                                            }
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
                        {this.getValueSummary("Cash", cashIcon, balance?.cashAvailable, <ClickLink onClick={() => this.viewParams.viewType.value = DashboardViewType.Distributions}>SEE DIVIDEND AND FEE TRANSACTIONS</ClickLink>)}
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
                                    <PieChart graphData={allocationByClass} animate />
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
}