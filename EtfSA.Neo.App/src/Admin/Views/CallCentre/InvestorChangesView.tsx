import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import InvestorChangesVM from './InvestorChangesVM';
import { IInvestorHistoryDto, IInvestorChangeDetailDto } from '../../ApiClients/CallCentreApiClient';

class InvestorChangesViewParams { }

@observer
export default class InvestorChangesView extends Views.ViewBase<InvestorChangesVM, InvestorChangesViewParams> {

    public static params = new InvestorChangesViewParams();

    constructor(props: unknown) {
        super("Investor Changes", InvestorChangesVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="investor-changes-view">
                <Neo.Card title="Investor Changes" icon="fa-exchange-alt">
                    <NeoGrid.Grid<IInvestorHistoryDto> items={vm.changes} keyProperty="investorHistoryId" isStriped showHover>
                        {(change) => (
                            <NeoGrid.RowGroup>
                                <NeoGrid.Row onClick={() => vm.toggleExpand(change)}>
                                    <NeoGrid.Column label="Investor Name">{change.investorName}</NeoGrid.Column>
                                    <NeoGrid.Column label="Changed By">{change.changedByName}</NeoGrid.Column>
                                    <NeoGrid.Column label="Date">{new Date(change.createDateTime).toLocaleDateString()}</NeoGrid.Column>
                                    <NeoGrid.Column label="Status">{change.changeStatus}</NeoGrid.Column>
                                    <NeoGrid.ButtonColumn label="Actions" width={160}>
                                        <Neo.Button size="sm" variant="success" onClick={(e: React.MouseEvent) => { e.stopPropagation(); vm.authorise(change); }} className="me-1" disabled={vm.taskRunner.isBusy}>
                                            <i className="fa fa-check me-1" />Authorise
                                        </Neo.Button>
                                        <Neo.Button size="sm" variant="danger" onClick={(e: React.MouseEvent) => { e.stopPropagation(); vm.showRejectModal(change); }} disabled={vm.taskRunner.isBusy}>
                                            <i className="fa fa-times me-1" />Reject
                                        </Neo.Button>
                                    </NeoGrid.ButtonColumn>
                                </NeoGrid.Row>
                                <NeoGrid.ChildRow isExpanded={vm.expandedId === change.investorHistoryId} isFullWidth>
                                    <Neo.Card title="Change Details">
                                        <NeoGrid.Grid<IInvestorChangeDetailDto> items={vm.changeDetails} isSmallTable borderType="bordered">
                                            {(detail) => (
                                                <NeoGrid.Row bodyClassName={detail.hasChanged ? 'table-warning' : ''}>
                                                    <NeoGrid.Column label="Field Name">{detail.fieldName}</NeoGrid.Column>
                                                    <NeoGrid.Column label="Old Value">{detail.oldValue}</NeoGrid.Column>
                                                    <NeoGrid.Column label="New Value">{detail.newValue}</NeoGrid.Column>
                                                </NeoGrid.Row>
                                            )}
                                        </NeoGrid.Grid>
                                    </Neo.Card>
                                </NeoGrid.ChildRow>
                            </NeoGrid.RowGroup>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {vm.rejectItem && (
                    <Neo.Modal
                        title="Reject Change"
                        show={!!vm.rejectItem}
                        onClose={() => vm.cancelReject()}
                        buttons={[{ text: "Reject", onClick: () => vm.confirmReject(), variant: "danger", disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <p>Reject changes for <strong>{vm.rejectItem.investorName}</strong>?</p>
                        <Neo.FormGroup bind={vm.rejectModel.meta.reason} input={{ rows: 3 }} />
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
