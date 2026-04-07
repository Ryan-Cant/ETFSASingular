import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import BankingAuthVM from './BankingAuthVM';
import { IBankingDocAuthorisationDto } from '../../ApiClients/CallCentreApiClient';

class BankingAuthViewParams { }

@observer
export default class BankingAuthView extends Views.ViewBase<BankingAuthVM, BankingAuthViewParams> {

    public static params = new BankingAuthViewParams();

    constructor(props: unknown) {
        super("Banking Authorisation", BankingAuthVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="banking-auth-view">
                <Neo.Card title="Banking Authorisation" icon="fa-university">
                    <NeoGrid.Grid<IBankingDocAuthorisationDto> items={vm.bankingDocs} keyProperty="investorBankDetailDocumentId" isStriped showHover>
                        {(doc) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column label="Investor Name">{doc.investorName}</NeoGrid.Column>
                                <NeoGrid.Column label="Bank Name">{doc.bankName}</NeoGrid.Column>
                                <NeoGrid.Column label="Account No">{doc.accountNo}</NeoGrid.Column>
                                <NeoGrid.Column label="Document Type">{doc.documentTypeName}</NeoGrid.Column>
                                <NeoGrid.Column label="Uploaded By">{doc.uploadedBy}</NeoGrid.Column>
                                <NeoGrid.ButtonColumn label="Actions" width={160}>
                                    <Neo.Button size="sm" variant="success" onClick={() => vm.authorise(doc)} className="me-1" disabled={vm.taskRunner.isBusy}>
                                        <i className="fa fa-check me-1" />Authorise
                                    </Neo.Button>
                                    <Neo.Button size="sm" variant="danger" onClick={() => vm.showRejectModal(doc)} disabled={vm.taskRunner.isBusy}>
                                        <i className="fa fa-times me-1" />Reject
                                    </Neo.Button>
                                </NeoGrid.ButtonColumn>
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {vm.rejectItem && (
                    <Neo.Modal
                        title="Reject Banking Document"
                        show={!!vm.rejectItem}
                        onClose={() => vm.cancelReject()}
                        buttons={[{ text: "Reject", onClick: () => vm.confirmReject(), variant: "danger", disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <p>Reject banking document for <strong>{vm.rejectItem.investorName}</strong> ({vm.rejectItem.bankName} - {vm.rejectItem.accountNo})?</p>
                        <Neo.FormGroup bind={vm.rejectModel.meta.reason} input={{ rows: 3 }} />
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
