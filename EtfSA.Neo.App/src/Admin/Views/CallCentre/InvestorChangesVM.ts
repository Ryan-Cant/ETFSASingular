import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IInvestorHistoryDto, IInvestorChangeDetailDto, ICallCentreApiClient } from '../../ApiClients/CallCentreApiClient';
import RejectReasonModel from '../../Models/RejectReasonModel';

@NeoModel
export default class InvestorChangesVM extends Views.ViewModelBase {

    public changes: IInvestorHistoryDto[] = [];
    public expandedId: number | null = null;
    public changeDetails: IInvestorChangeDetailDto[] = [];
    public rejectItem: IInvestorHistoryDto | null = null;
    public rejectModel = new RejectReasonModel();

    private apiClient: ICallCentreApiClient;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    ) {
        super(taskRunner);
        this.apiClient = AppService.get(AdminTypes.ApiClients.CallCentreApiClient);
    }

    public async initialise() {
        await this.loadData();
    }

    public async loadData() {
        await this.taskRunner.run(async () => {
            const response = await this.apiClient.getPendingChanges();
            runInAction(() => {
                this.changes = response.data;
                this.expandedId = null;
                this.changeDetails = [];
            });
        });
    }

    public async toggleExpand(change: IInvestorHistoryDto) {
        if (this.expandedId === change.investorHistoryId) {
            this.expandedId = null;
            this.changeDetails = [];
            return;
        }
        await this.taskRunner.run(async () => {
            const response = await this.apiClient.getChangeDetails(change.investorHistoryId);
            runInAction(() => {
                this.expandedId = change.investorHistoryId;
                this.changeDetails = response.data;
            });
        });
    }

    public async authorise(change: IInvestorHistoryDto) {
        await this.taskRunner.run(async () => {
            await this.apiClient.authoriseChange({ id: change.investorHistoryId, approved: true });
            this.notifications.addSuccess("Change", "Authorised successfully.");
            await this.loadData();
        });
    }

    public showRejectModal(change: IInvestorHistoryDto) {
        this.rejectItem = change;
        this.rejectModel = new RejectReasonModel();
    }

    public cancelReject() {
        this.rejectItem = null;
    }

    public async confirmReject() {
        if (!this.rejectItem) return;
        const id = this.rejectItem.investorHistoryId;
        const reason = this.rejectModel.reason;
        await this.taskRunner.run(async () => {
            await this.apiClient.authoriseChange({ id, approved: false, reason });
            runInAction(() => {
                this.rejectItem = null;
            });
            this.notifications.addSuccess("Change", "Rejected successfully.");
            await this.loadData();
        });
    }
}
