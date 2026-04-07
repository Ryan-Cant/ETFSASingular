import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import DocumentAuthVM from './DocumentAuthVM';
import { IDocumentAuthorisationDto } from '../../ApiClients/CallCentreApiClient';

class DocumentAuthViewParams { }

@observer
export default class DocumentAuthView extends Views.ViewBase<DocumentAuthVM, DocumentAuthViewParams> {

    public static params = new DocumentAuthViewParams();

    constructor(props: unknown) {
        super("Document Authorisation", DocumentAuthVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="document-auth-view">
                <Neo.Card title="Document Authorisation" icon="fa-file-alt">
                    <NeoGrid.Grid<IDocumentAuthorisationDto> items={vm.documents} keyProperty="investorDocumentId" isStriped showHover>
                        {(doc) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column label="Investor Name">{doc.investorName}</NeoGrid.Column>
                                <NeoGrid.Column label="Document Type">{doc.documentTypeName}</NeoGrid.Column>
                                <NeoGrid.Column label="Document Name">{doc.documentName}</NeoGrid.Column>
                                <NeoGrid.Column label="Uploaded By">{doc.uploadedBy}</NeoGrid.Column>
                                <NeoGrid.Column label="Upload Date">{new Date(doc.uploadDate).toLocaleDateString()}</NeoGrid.Column>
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
                        title="Reject Document"
                        show={!!vm.rejectItem}
                        onClose={() => vm.cancelReject()}
                        buttons={[{ text: "Reject", onClick: () => vm.confirmReject(), variant: "danger", disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <p>Reject document <strong>{vm.rejectItem.documentName}</strong> for <strong>{vm.rejectItem.investorName}</strong>?</p>
                        <Neo.FormGroup bind={vm.rejectModel.meta.reason} input={{ rows: 3 }} />
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
