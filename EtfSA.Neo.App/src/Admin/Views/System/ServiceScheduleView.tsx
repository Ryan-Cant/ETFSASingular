import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import ServiceScheduleVM from './ServiceScheduleVM';
import { IServerProgram, IServerProgramLog } from '../../ApiClients/SystemApiClient';

class ServiceScheduleViewParams { }

@observer
export default class ServiceScheduleView extends Views.ViewBase<ServiceScheduleVM, ServiceScheduleViewParams> {

    public static params = new ServiceScheduleViewParams();

    constructor(props: unknown) {
        super("Service Schedule", ServiceScheduleVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="service-schedule-view">
                <Neo.Card title="Service Schedule" icon="fa-clock">
                    <NeoGrid.Grid<IServerProgram> items={vm.programs} keyProperty="serverProgramId" isStriped showHover>
                        {(program) => (
                            <NeoGrid.RowGroup>
                                <NeoGrid.Row>
                                    <NeoGrid.Column label="Program Name">{program.programName}</NeoGrid.Column>
                                    <NeoGrid.Column label="Info" hideBelow="lg">{program.info}</NeoGrid.Column>
                                    <NeoGrid.Column label="Interval (ms)" width={120} alignment="right">{program.intervalMs.toLocaleString()}</NeoGrid.Column>
                                    <NeoGrid.Column label="Active" width={70} alignment="center">{program.activeInd ? 'Yes' : 'No'}</NeoGrid.Column>
                                    <NeoGrid.Column label="Last Run" hideBelow="md">{vm.formatDate(program.lastRunDate)}</NeoGrid.Column>
                                    <NeoGrid.Column label="Next Run" hideBelow="md">{vm.formatDate(program.nextRunDate)}</NeoGrid.Column>
                                    <NeoGrid.ButtonColumn label="Actions" width={100}>
                                        <Neo.Button size="sm" variant="info" onClick={() => vm.onEditClick(program)} className="me-1">
                                            <i className="fa fa-edit" />
                                        </Neo.Button>
                                        <Neo.Button size="sm" variant="secondary" onClick={() => vm.viewLogs(program.serverProgramId)}>
                                            <i className="fa fa-list" />
                                        </Neo.Button>
                                    </NeoGrid.ButtonColumn>
                                </NeoGrid.Row>
                                <NeoGrid.ChildRow isExpanded={vm.logsForProgramId === program.serverProgramId} isFullWidth>
                                    <Neo.Card title="Recent Logs">
                                        {vm.logs.length === 0 && <p className="text-muted mb-0">No logs available.</p>}
                                        {vm.logs.length > 0 && (
                                            <div style={{ maxHeight: '300px', overflowY: 'auto' }}>
                                                <NeoGrid.Grid<IServerProgramLog> items={vm.logs} isSmallTable borderType="bordered">
                                                    {(log) => (
                                                        <NeoGrid.Row>
                                                            <NeoGrid.Column label="Date" width={180}>{vm.formatDate(log.runDate)}</NeoGrid.Column>
                                                            <NeoGrid.Column label="Message">{log.message}</NeoGrid.Column>
                                                        </NeoGrid.Row>
                                                    )}
                                                </NeoGrid.Grid>
                                            </div>
                                        )}
                                    </Neo.Card>
                                </NeoGrid.ChildRow>
                            </NeoGrid.RowGroup>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {vm.editProgram && (
                    <Neo.Modal
                        title={`Edit: ${vm.editProgram.programName}`}
                        show={!!vm.editProgram}
                        onClose={() => vm.onCancelEdit()}
                        buttons={[{ text: "Save", onClick: () => vm.saveProgram(), disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <div>
                            <Neo.FormGroup bind={vm.editProgram.meta.intervalMs} />
                            <Neo.FormGroup bind={vm.editProgram.meta.info} input={{ rows: 3 }} />
                            <Neo.FormGroup bind={vm.editProgram.meta.activeInd} input={{ type: "checkbox", label: "Active" }} />
                        </div>
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
