import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IDocumentAuthorisationDto, ICallCentreApiClient } from '../../ApiClients/CallCentreApiClient';
import RejectReasonModel from '../../Models/RejectReasonModel';

@NeoModel
export default class DocumentAuthVM extends Views.ViewModelBase {

    public documents: IDocumentAuthorisationDto[] = [];
    public rejectItem: IDocumentAuthorisationDto | null = null;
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
            const response = await this.apiClient.getPendingDocuments();
            runInAction(() => {
                this.documents = response.data;
            });
        });
    }

    public async authorise(doc: IDocumentAuthorisationDto) {
        await this.taskRunner.run(async () => {
            await this.apiClient.authoriseDocument({ id: doc.investorDocumentId, approved: true });
            this.notifications.addSuccess("Document", "Authorised successfully.");
            await this.loadData();
        });
    }

    public showRejectModal(doc: IDocumentAuthorisationDto) {
        this.rejectItem = doc;
        this.rejectModel = new RejectReasonModel();
    }

    public cancelReject() {
        this.rejectItem = null;
    }

    public async confirmReject() {
        if (!this.rejectItem) return;
        const id = this.rejectItem.investorDocumentId;
        const reason = this.rejectModel.reason;
        await this.taskRunner.run(async () => {
            await this.apiClient.authoriseDocument({ id, approved: false, reason });
            runInAction(() => {
                this.rejectItem = null;
            });
            this.notifications.addSuccess("Document", "Rejected successfully.");
            await this.loadData();
        });
    }
}
