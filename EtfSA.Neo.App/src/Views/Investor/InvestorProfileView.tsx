import React from 'react';
import { Neo } from '@singularsystems/neo-react';
import InvestorProfileVM from './InvestorProfileVM';
import { observer } from 'mobx-react';
import ETViewBase from '../ETViewBase';
import PopoverButton from '../../App/Components/PopoverButton';
import verified from '../../assets/img/verified.png';
import verified2x from '../../assets/img/verified@2x.png';
import declined from '../../assets/img/declined.png';
import declined2x from '../../assets/img/declined@2x.png';

@observer
export default class InvestorProfileView extends ETViewBase<InvestorProfileVM> {

    constructor(props: unknown) {
        super("Investor Profile", InvestorProfileVM, props);
    }

    public render() {
        const viewModel = this.viewModel,
            investorInfo = viewModel.investorInfo;

        return (
            <div>
			    <div className="investor-selection-component">
                    <div className="investor-type-heading">
                        <div className="investor-type">
                            <span>{investorInfo.investorType} Account</span>
                            <PopoverButton menuItems={[{ text: "Coming soon...", onClick: () => {} }]} />
                        </div>
                        <div className="investor-name">
                            {investorInfo.fullName}
                        </div>
                    </div>
                    <div className="investment-type-heading">
                        <span>Investment Type</span>
                        <PopoverButton menuItems={[{ text: "Coming soon...", onClick: () => {} }]} />
                    </div>
                </div>

                <div className="mt-4">

                    <Neo.GridLayout md={2} xl={3} verticalSpace="2rem">

                        <div className="content-box">
                            <div className="dashboard-status-box">
                                <div>
                                    <span>Identification Document</span>
                                    <a href="/">VIEW ID</a>
                                </div>
                                <div>
                                    {this.getImage(1)}
                                </div>
                            </div>
                        </div>
                        <div className="content-box">
                            <div className="dashboard-status-box">
                                <div>
                                    <span>Proof of residence</span>
                                    <a href="/">VIEW PROOF</a>
                                    <small>Please note your name change has been submitted. Once verified by the etfSA team you’ll be able to trade on this account again</small>
                                    <div className="mt-3">
                                        <Neo.Button isOutline>UPLOAD NEW</Neo.Button>
                                    </div>
                                </div>
                                <div>
                                    {this.getImage(2)}
                                </div>
                            </div>
                        </div>
                        <div className="content-box">
                            <div className="dashboard-status-box">
                                <div>
                                    <span>Bank Details</span>
                                    <a href="/">VIEW DETAILS</a>
                                </div>
                                <div>
                                    {this.getImage(1)}
                                </div>
                            </div>
                        </div>
                        <div className="content-box">
                            <div className="dashboard-status-box">
                                <div>
                                    <span>Tax Details</span>
                                    <a href="/">VIEW DETAILS</a>
                                </div>
                                <div>
                                    {this.getImage(1)}
                                </div>
                            </div>
                        </div>
                        <div className="content-box">
                            <div className="dashboard-status-box">
                                <div>
                                    <span>Additional Bank Account</span>
                                    <a href="/">VIEW DETAILS</a>
                                </div>
                                <div>
                                    {this.getImage(1)}
                                </div>
                            </div>
                        </div>
                    </Neo.GridLayout>
                </div>
				
            </div>
        );
    }

    private getImage(statusId: number) {
        if (statusId === 1) {
            return <img src={verified} srcSet={verified2x} alt="Verified" />
        } else if (statusId === 2) {
            return <img src={declined} srcSet={declined2x} alt="Verified" />
        } else {
            return <span>Pending</span>
        }
    }
}