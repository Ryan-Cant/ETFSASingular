import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IUserCommentDto, ISaveUserCommentRequest, ICallCentreApiClient } from '../../ApiClients/CallCentreApiClient';
import { IMaintenanceApiClient } from '../../Maintenance/MaintenanceApiClient';
import EditCommentModel from '../../Models/EditCommentModel';
import SearchCriteriaModel from '../../Models/SearchCriteriaModel';

export interface ICallTypeOption {
    callTypeId: number;
    callTypeName: string;
}

@NeoModel
export default class OperatorCommentsVM extends Views.ViewModelBase {

    public searchCriteria = new SearchCriteriaModel();
    public comments: IUserCommentDto[] = [];
    public editComment: EditCommentModel | null = null;
    public isNew: boolean = false;
    public deleteConfirmComment: IUserCommentDto | null = null;
    public currentInvestorId: number | null = null;
    public callTypes: ICallTypeOption[] = [];

    private apiClient: ICallCentreApiClient;
    private maintenanceApiClient: IMaintenanceApiClient;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    ) {
        super(taskRunner);
        this.apiClient = AppService.get(AdminTypes.ApiClients.CallCentreApiClient);
        this.maintenanceApiClient = AppService.get(AdminTypes.ApiClients.MaintenanceApiClient);
    }

    public async initialise() {
        await this.taskRunner.run(async () => {
            const response = await this.maintenanceApiClient.lookup('call-type');
            runInAction(() => {
                this.callTypes = response.data as unknown as ICallTypeOption[];
            });
        });
    }

    public async searchComments() {
        const investorId = parseInt(this.searchCriteria.searchTerm, 10);
        if (isNaN(investorId) || investorId <= 0) {
            this.notifications.addWarning("Search", "Please enter a valid investor ID.");
            return;
        }
        await this.taskRunner.run(async () => {
            const response = await this.apiClient.getComments(investorId);
            runInAction(() => {
                this.comments = response.data;
                this.currentInvestorId = investorId;
            });
        });
    }

    public onAddClick() {
        if (!this.currentInvestorId) {
            this.notifications.addWarning("Comment", "Search for an investor first.");
            return;
        }
        this.isNew = true;
        const model = new EditCommentModel();
        model.investorId = this.currentInvestorId;
        model.callTypeId = this.callTypes.length > 0 ? this.callTypes[0].callTypeId : 0;
        this.editComment = model;
    }

    public onEditClick(comment: IUserCommentDto) {
        this.isNew = false;
        const model = new EditCommentModel();
        model.userCommentId = comment.userCommentId;
        model.investorId = comment.investorId;
        model.callTypeId = comment.callTypeId;
        model.comment = comment.comment;
        this.editComment = model;
    }

    public onDeleteClick(comment: IUserCommentDto) {
        this.deleteConfirmComment = comment;
    }

    public cancelDelete() {
        this.deleteConfirmComment = null;
    }

    public async save() {
        if (!this.editComment) return;
        const request: ISaveUserCommentRequest = {
            userCommentId: this.editComment.userCommentId,
            investorId: this.editComment.investorId,
            callTypeId: this.editComment.callTypeId,
            comment: this.editComment.comment,
        };
        await this.taskRunner.run(async () => {
            await this.apiClient.saveComment(request);
            runInAction(() => {
                this.editComment = null;
            });
            this.notifications.addSuccess("Comment", "Saved successfully.");
            if (this.currentInvestorId) {
                const response = await this.apiClient.getComments(this.currentInvestorId);
                runInAction(() => {
                    this.comments = response.data;
                });
            }
        });
    }

    public async confirmDelete() {
        if (!this.deleteConfirmComment) return;
        const commentId = this.deleteConfirmComment.userCommentId;
        await this.taskRunner.run(async () => {
            await this.apiClient.deleteComment(commentId);
            runInAction(() => {
                this.deleteConfirmComment = null;
            });
            this.notifications.addSuccess("Comment", "Deleted successfully.");
            if (this.currentInvestorId) {
                const response = await this.apiClient.getComments(this.currentInvestorId);
                runInAction(() => {
                    this.comments = response.data;
                });
            }
        });
    }
}
