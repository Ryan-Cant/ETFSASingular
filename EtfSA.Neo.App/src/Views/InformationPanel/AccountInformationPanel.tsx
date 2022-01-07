import React from 'react';
import InfoPanel from '../../App/Components/InfoPanel';
import { observer } from 'mobx-react';
import { Neo } from '@singularsystems/neo-react';
import AccountInformationVM, { InfoPanelView } from './AccountInformationVM';
import AccountIdentityInfo, { AccountIdentityEditModal } from './Components/AccountIdentityInfo';
import AccountAddressInfo, { AccountAddressEditModal } from './Components/AccountAddressInfo';
import { BankDetailsInfo, ThirdPartyBankDetailsInfo, BankDetailsEditModal, ThirdPartyBankDetailsEditModal } from './Components/BankDetailsInfo';
import TaxInfo, { TaxDetailsEditModal } from './Components/TaxInfo';
import { observable } from 'mobx';

interface IAccountInformationProps {
   viewModel: AccountInformationVM;
}

@observer
export default class AccountInformationPanel extends React.Component<IAccountInformationProps> {

    @observable
    private hidingSelectedView = false;

    private selectView(view: InfoPanelView) {
        this.props.viewModel.selectedView = view;
    }

    private hideSelectedView() {
        this.hidingSelectedView = true;
        setTimeout(() => {
            this.props.viewModel.selectedView = null;
            this.hidingSelectedView = false;
        }, 400);
    }

    public render() {
        const viewModel = this.props.viewModel;

        return (
            <>  
                {viewModel.showAccountInformationPanel && 
                    <InfoPanel onHide={() => viewModel.endHideInfoPanel()} beginHide={viewModel.hidingInformationPanel} arrowAnchorSelector=".user-settings-icon">
                        
                            <div className="account-information-panel">
                                {this.renderHomeView(viewModel.selectedView === null || this.hidingSelectedView)}
                                
                                <div className={"animation-slide-x account-information-details " +  (viewModel.selectedView !== null && !this.hidingSelectedView ? "show" : "hide")}>
                                    <a className="back" href="/" onClick={e => {this.hideSelectedView(); e.preventDefault();}}><i className="fa fa-angle-left"/> Back to Settings</a>

                                    <Neo.Loader task={this.props.viewModel.taskRunner}>
                                        {viewModel.investor && 
                                            <>
                                                {viewModel.selectedView === InfoPanelView.Identity && <AccountIdentityInfo viewModel={viewModel} />}
                                                {viewModel.selectedView === InfoPanelView.Address && <AccountAddressInfo viewModel={viewModel} />}
                                                {viewModel.selectedView === InfoPanelView.BankDetails && <BankDetailsInfo viewModel={viewModel} />}
                                                {viewModel.selectedView === InfoPanelView.AdditionalBankDetails && <ThirdPartyBankDetailsInfo viewModel={viewModel} />}
                                                {viewModel.selectedView === InfoPanelView.TaxDetails && <TaxInfo viewModel={viewModel} />}
                                            </>}
                                    </Neo.Loader>
                                </div>
                            </div>
                    </InfoPanel>}

                <AccountIdentityEditModal viewModel={viewModel} />
                <AccountAddressEditModal viewModel={viewModel} />
                <BankDetailsEditModal viewModel={viewModel} />
                <ThirdPartyBankDetailsEditModal viewModel={viewModel} />
                <TaxDetailsEditModal viewModel={viewModel} />
            </>
        )
    }

    private renderHomeView(visible: boolean) {
        return (
            <div className={"animation-slide-x account-information-home " + (visible ? "show" : "hide")}>
                <Neo.Loader task={this.props.viewModel.taskRunner}>
                    <h4>Authorised Individual</h4>

                    {this.renderMainLink("ID", InfoPanelView.Identity)}
                    {this.renderMainLink("Proof of Residence", InfoPanelView.Address)}

                    <h4 className="mt-5">Other</h4>

                    {this.renderMainLink("Bank Details", InfoPanelView.BankDetails)}
                    {this.renderMainLink("Tax Details", InfoPanelView.TaxDetails)}
                    {this.renderMainLink("3rd Party Bank Account", InfoPanelView.AdditionalBankDetails)}
                </Neo.Loader>
            </div>
        )
    }

    private renderMainLink(text: string, view: InfoPanelView) {
        return (
            <a className="link-with-arrow" href="/" onClick={e => {this.selectView(view); e.preventDefault()}}>
                {text} <i className="fa fa-angle-right" />
            </a>
        )
    }
}