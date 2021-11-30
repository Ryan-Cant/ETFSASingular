import * as React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import InvestmentSelectionComponent from '../App/Components/InvestmentSelectionComponent';
import DashboardVM from './DashboardVM';
import openBox from '../assets/img/opened-white-box.svg';

@observer
export default class Dashboard extends Views.ViewBase<DashboardVM> {

    constructor(props: unknown) {
        super("", DashboardVM, props);
    }

    public render() {
        const viewModel = this.viewModel,
            portfolioBalance = viewModel.portfolioBalance,
            hasInvestments = portfolioBalance?.hasInvestments;
            
        return (
            <div>
                <InvestmentSelectionComponent />

                {portfolioBalance && 
                    <div>
                        {!hasInvestments && 
                            <div className="dashboard-invest-now">
                                <div>
                                    <img src={openBox} alt="Invest Now" />
                                </div>
                                
                                <Neo.Button className="mt-3">Invest Now</Neo.Button>
                            </div>}
                    </div>}
            </div>
        )
    }
}