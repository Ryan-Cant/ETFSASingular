import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IServerProgram, IServerProgramLog, ISystemApiClient } from '../../ApiClients/SystemApiClient';
import EditProgramModel from '../../Models/EditProgramModel';

@NeoModel
export default class ServiceScheduleVM extends Views.ViewModelBase {

    public programs: IServerProgram[] = [];
    public editProgram: EditProgramModel | null = null;
    public logs: IServerProgramLog[] = [];
    public logsForProgramId: number | null = null;

    private apiClient: ISystemApiClient;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    ) {
        super(taskRunner);
        this.apiClient = AppService.get(AdminTypes.ApiClients.SystemApiClient);
    }

    public async initialise() {
        await this.loadPrograms();
    }

    public async loadPrograms() {
        await this.taskRunner.run(async () => {
            const response = await this.apiClient.getPrograms();
            runInAction(() => {
                this.programs = response.data;
            });
        });
    }

    public onEditClick(program: IServerProgram) {
        const model = new EditProgramModel();
        model.serverProgramId = program.serverProgramId;
        model.programName = program.programName;
        model.info = program.info || '';
        model.intervalMs = program.intervalMs;
        model.activeInd = program.activeInd;
        this.editProgram = model;
    }

    public onCancelEdit() {
        this.editProgram = null;
    }

    public async saveProgram() {
        if (!this.editProgram) {
            return;
        }
        const { serverProgramId, info, intervalMs, activeInd } = this.editProgram;
        await this.taskRunner.run(async () => {
            await this.apiClient.updateProgram(serverProgramId, { intervalMs, activeInd, info });
            runInAction(() => {
                this.editProgram = null;
            });
            this.notifications.addSuccess("Service Schedule", "Program updated.");
            await this.loadPrograms();
        });
    }

    public async viewLogs(programId: number) {
        if (this.logsForProgramId === programId) {
            this.logsForProgramId = null;
            this.logs = [];
            return;
        }
        await this.taskRunner.run(async () => {
            const response = await this.apiClient.getProgramLogs(programId);
            runInAction(() => {
                this.logs = response.data;
                this.logsForProgramId = programId;
            });
        });
    }

    public formatDate(dateStr: string | null): string {
        if (!dateStr) {
            return '—';
        }
        return new Date(dateStr).toLocaleString();
    }
}
