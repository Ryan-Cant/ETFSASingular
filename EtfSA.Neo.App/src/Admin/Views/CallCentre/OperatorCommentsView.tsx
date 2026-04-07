import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import OperatorCommentsVM from './OperatorCommentsVM';
import { IUserCommentDto } from '../../ApiClients/CallCentreApiClient';

class OperatorCommentsViewParams { }

@observer
export default class OperatorCommentsView extends Views.ViewBase<OperatorCommentsVM, OperatorCommentsViewParams> {

    public static params = new OperatorCommentsViewParams();

    constructor(props: unknown) {
        super("Operator Comments", OperatorCommentsVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="operator-comments-view">
                <Neo.Card title="Operator Comments" icon="fa-comments"
                    headerElements={
                        <Neo.Form model={vm.searchCriteria} onSubmit={() => vm.searchComments()} className="d-flex align-items-center">
                            <Neo.FormGroup bind={vm.searchCriteria.meta.searchTerm} placeholder="Enter Investor ID..." suppressLabel className="me-2 mb-0" />
                            <Neo.Button variant="primary" isSubmit disabled={vm.taskRunner.isBusy} size="sm">
                                <i className="fas fa-search me-1" /> Search
                            </Neo.Button>
                        </Neo.Form>
                    }>

                    {vm.currentInvestorId && (
                        <div className="d-flex justify-content-between align-items-center mb-3">
                            <Neo.Badge variant="info">Investor #{vm.currentInvestorId}</Neo.Badge>
                            <Neo.Button variant="success" size="sm" onClick={() => vm.onAddClick()}>
                                <i className="fa fa-plus me-1" /> Add Comment
                            </Neo.Button>
                        </div>
                    )}

                    <NeoGrid.Grid<IUserCommentDto> items={vm.comments} keyProperty="userCommentId" isStriped showHover>
                        {(comment) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column label="Call Type">{comment.callTypeName}</NeoGrid.Column>
                                <NeoGrid.Column label="Date" width={120}>{new Date(comment.commentDate).toLocaleDateString()}</NeoGrid.Column>
                                <NeoGrid.Column label="Comment">{comment.comment}</NeoGrid.Column>
                                <NeoGrid.Column label="Created By" hideBelow="md">{comment.operatorName}</NeoGrid.Column>
                                <NeoGrid.ButtonColumn label="Actions" width={100}>
                                    <Neo.Button size="sm" variant="info" onClick={() => vm.onEditClick(comment)} className="me-1">
                                        <i className="fa fa-edit" />
                                    </Neo.Button>
                                    <Neo.Button size="sm" variant="danger" onClick={() => vm.onDeleteClick(comment)}>
                                        <i className="fa fa-trash" />
                                    </Neo.Button>
                                </NeoGrid.ButtonColumn>
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {vm.editComment && (
                    <Neo.Modal
                        title={vm.isNew ? 'Add Comment' : 'Edit Comment'}
                        show={!!vm.editComment}
                        onClose={() => vm.editComment = null}
                        buttons={[{ text: "Save", onClick: () => vm.save(), disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <Neo.FormGroup bind={vm.editComment.meta.callTypeId} select={{ items: vm.callTypes, displayMember: "callTypeName", valueMember: "callTypeId" }} />
                        <Neo.FormGroup bind={vm.editComment.meta.comment} input={{ rows: 4 }} />
                    </Neo.Modal>
                )}

                {vm.deleteConfirmComment && (
                    <Neo.Modal
                        title="Delete Comment"
                        show={!!vm.deleteConfirmComment}
                        onClose={() => vm.cancelDelete()}
                        buttons={[{ text: "Delete", onClick: () => vm.confirmDelete(), variant: "danger", disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <p>Are you sure you want to delete this comment?</p>
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
