import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IBankingDocAuthorisationDto, ICallCentreApiClient } from '../../ApiClients/CallCentreApiClient';
import RejectReasonModel from '../../Models/RejectReasonModel';

@NeoModel
export default class BankingAuthVM extends Views.ViewModelBase {

    public bankingDocs: IBankingDocAuthorisationDto[] = [];
    public rejectItem: IBankingDocAuthorisationDto | null = null;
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
            const response = await this.apiClient.getPendingBanking();
            runInAction(() => {
                this.bankingDocs = response.data;
            });
        });
    }

    public async authorise(doc: IBankingDocAuthorisationDto) {
        await this.taskRunner.run(async () => {
            await this.apiClient.authoriseBanking({ id: doc.investorBankDetailDocumentId, approved: true });
            this.notifications.addSuccess("Banking", "Authorised successfully.");
            await this.loadData();
        });
    }

    public showRejectModal(doc: IBankingDocAuthorisationDto) {
        this.rejectItem = doc;
        this.rejectModel = new RejectReasonModel();
    }

    public cancelReject() {
        this.rejectItem = null;
    }

    public async confirmReject() {
        if (!this.rejectItem) return;
        const id = this.rejectItem.investorBankDetailDocumentId;
        const reason = this.rejectModel.reason;
        await this.taskRunner.run(async () => {
            await this.apiClient.authoriseBanking({ id, approved: false, reason });
            runInAction(() => {
                this.rejectItem = null;
            });
            this.notifications.addSuccess("Banking", "Rejected successfully.");
            await this.loadData();
        });
    }
}
