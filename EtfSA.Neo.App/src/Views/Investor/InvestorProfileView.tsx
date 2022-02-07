import React from 'react';
import { Neo } from '@singularsystems/neo-react';
import InvestorProfileVM from './InvestorProfileVM';
import { observer } from 'mobx-react';
import ETViewBase from '../ETViewBase';
import InvestmentSelectionComponent from '../Dashboard/Components/InvestmentSelectionComponent';
import StatusImage from '../../App/Components/StatusImage';
import { InfoPanelView } from '../InformationPanel/AccountInformationVM';
import ClickLink from '../../App/Components/ClickLink';
import { EnumItems } from '../../Models/Demo/DropDownModel';

@observer
export default class InvestorProfileView extends ETViewBase<InvestorProfileVM> {

    constructor(props: unknown) {
        super("Investor Profile", InvestorProfileVM, props);
    }

    public render() {
        const viewModel = this.viewModel,
            investorService = viewModel.investorService,
            investorData = investorService.investorData!,
            ficaStatuses = investorData.ficaStatuses;
        return (
            <div>
                <InvestmentSelectionComponent hideInvestmentType />

                <div className="mt-4">

                    {ficaStatuses &&
                        <Neo.GridLayout md={2} xl={3} verticalSpace="2rem">

                            {this.getSection(ficaStatuses.identityStatus,
                                <div>
                                    <span>Identification Document</span>
                                    <ClickLink onClick={() => investorService.beginShowAccountInformationPanel(InfoPanelView.Identity)}>VIEW ID</ClickLink>
                                    {(ficaStatuses.identityStatus = 3,
                                        <small>{ficaStatuses.identityFailedReason}</small>)}
                                </div>)}

                            {this.getSection(ficaStatuses.addressStatus,
                                <div>
                                    <span>Proof of residence</span>
                                    {ficaStatuses.addressStatus === 3 ?
                                        <div>
                                            <small>{ficaStatuses.addressFailedReason}</small>
                                            <div className="mt-3">                                         
                                                <Neo.Button isOutline onClick={() => investorData.accountInformationVM.beginEditAddress(this.taskRunner)}>UPLOAD NEW</Neo.Button>
                                            </div>
                                        </div> :
                                        <ClickLink onClick={() => investorService.beginShowAccountInformationPanel(InfoPanelView.Address)}>VIEW PROOF</ClickLink>}              
                                </div>)}

                            {this.getSection(ficaStatuses.bankDetailsStatus,
                                <div>
                                    <span>Bank Details</span>
                                    <ClickLink onClick={() => investorService.beginShowAccountInformationPanel(InfoPanelView.BankDetails)}>VIEW DETAILS</ClickLink>
                                </div>)}

                            {this.getSection(ficaStatuses.taxStatus,
                                <div>
                                    <span>Tax Details</span>
                                    {ficaStatuses.taxStatus === 3 ?
                                        <div>
                                            <small>{ficaStatuses.taxFailedReason}</small>
                                            <div className="mt-3">                                         
                                                <Neo.Button isOutline onClick={() => investorData.accountInformationVM.beginEditTaxDetails()}>UPLOAD NEW</Neo.Button>
                                            </div>
                                        </div> :
                                        <ClickLink onClick={() => investorService.beginShowAccountInformationPanel(InfoPanelView.TaxDetails)}>VIEW DETAILS</ClickLink>}
                                </div>)}

                            {this.getSection(ficaStatuses.checkBankDetailsThirdPartyStatus,
                                <div>
                                    <span>3rd Party Bank Account</span>
                                    {ficaStatuses.thirdPartyBankDetailsStatus === 0 ? 
                                    <div className="mt-2">
                                        <ClickLink onClick={() => investorData.accountInformationVM.beginEdit3rdPartyBankDetails()}><i className="fa fa-plus" /> Add 3rd Party Bank Details</ClickLink>
                                    </div> : 
                                    <ClickLink onClick={() => investorService.beginShowAccountInformationPanel(InfoPanelView.AdditionalBankDetails)}>VIEW DETAILS</ClickLink>}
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
                    <div className="pr-2">
                        {content}
                    </div>
                    <div>
                        <StatusImage status={statusId} />
                    </div>
                </div>
            </div>
        )
    }
}