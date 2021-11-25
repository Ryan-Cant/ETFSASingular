import React from 'react';
import { Neo } from '@singularsystems/neo-react';
import InvestorProfileVM from './InvestorProfileVM';
import { observer } from 'mobx-react';
import ETViewBase from '../ETViewBase';
import verified from '../../assets/img/verified.png';
import verified2x from '../../assets/img/verified@2x.png';
import declined from '../../assets/img/declined.png';
import declined2x from '../../assets/img/declined@2x.png';
import InvestmentSelectionComponent from '../../App/Components/InvestmentSelectionComponent';
import { FicaStatus } from '../../Models/Enums/FicaStatus';

@observer
export default class InvestorProfileView extends ETViewBase<InvestorProfileVM> {

    constructor(props: unknown) {
        super("Investor Profile", InvestorProfileVM, props);
    }

    public render() {
        const viewModel = this.viewModel,
            ficaStatuses = viewModel.ficaStatuses;

        return (
            <div>
                <InvestmentSelectionComponent hideInvestmentType />

                <div className="mt-4">

                    {ficaStatuses &&
                        <Neo.GridLayout md={2} xl={3} verticalSpace="2rem">

                            {this.getSection(ficaStatuses.identityStatus,
                                <div>
                                    <span>Identification Document</span>
                                    <a href="/">VIEW ID</a>
                                </div>)}

                            {this.getSection(ficaStatuses.addressStatus,
                                <div>
                                    <span>Proof of residence</span>
                                    <a href="/">VIEW PROOF</a>
                                    <small>Please note your name change has been submitted. Once verified by the etfSA team you’ll be able to trade on this account again</small>
                                    <div className="mt-3">
                                        <Neo.Button isOutline>UPLOAD NEW</Neo.Button>
                                    </div>
                                </div>)}

                            {this.getSection(ficaStatuses.bankDetailsStatus,
                                <div>
                                    <span>Bank Details</span>
                                    <a href="/">VIEW DETAILS</a>
                                </div>)}

                            {this.getSection(ficaStatuses.taxStatus,
                                <div>
                                    <span>Tax Details</span>
                                    <a href="/">VIEW DETAILS</a>
                                </div>)}

                            {this.getSection(ficaStatuses.bankDetailsThirdPartyStatus,
                                <div>
                                    <span>Additional Bank Account</span>
                                    {ficaStatuses.thirdPartyBankDetailsCount === 0 ? <p className="mt-2">None linked</p> : <a href="/">VIEW DETAILS</a>}
                                </div>)}

                        </Neo.GridLayout>}
                </div>

            </div>
        );
    }

    private getSection(statusId: number | null, content: JSX.Element) {
        return (
            <div className="content-box">
                <div className="dashboard-status-box">
                    <div>
                        {content}
                    </div>
                    <div>
                        {this.getImage(statusId)}
                    </div>
                </div>
            </div>
        )
    }

    private getImage(statusId: FicaStatus | null) {
        if (statusId) {
            if (statusId === FicaStatus.Approved) {
                return <img src={verified} srcSet={verified2x} alt="Verified" />
            } else if (statusId === FicaStatus.Rejected) {
                return <img src={declined} srcSet={declined2x} alt="Declined" />
            } else {
                return <span>Pending</span>
            }
        } else {
            return null;
        }   
    }
}