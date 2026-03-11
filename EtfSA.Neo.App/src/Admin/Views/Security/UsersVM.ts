import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IUserDto, ISaveUserRequest, ISecurityGroupDto, IUserManagementApiClient } from '../../ApiClients/UserManagementApiClient';
import EditUserModel from '../../Models/EditUserModel';
import SearchCriteriaModel from '../../Models/SearchCriteriaModel';

@NeoModel
export default class UsersVM extends Views.ViewModelBase {

    public users: IUserDto[] = [];
    public groups: ISecurityGroupDto[] = [];
    public editUser: EditUserModel | null = null;
    public isNew: boolean = false;
    public deleteConfirmUser: IUserDto | null = null;
    public searchCriteria = new SearchCriteriaModel();

    private apiClient: IUserManagementApiClient;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    ) {
        super(taskRunner);
        this.apiClient = AppService.get(AdminTypes.ApiClients.UserManagementApiClient);
    }

    public async initialise() {
        await this.loadData();
    }

    public async loadData() {
        await this.taskRunner.run(async () => {
            const [usersResp, groupsResp] = await Promise.all([
                this.apiClient.getUsers(),
                this.apiClient.getGroups(),
            ]);
            runInAction(() => {
                this.users = usersResp.data;
                this.groups = groupsResp.data;
            });
        });
    }

    public get filteredUsers(): IUserDto[] {
        if (!this.searchCriteria.searchTerm) return this.users;
        const search = this.searchCriteria.searchTerm.toLowerCase();
        return this.users.filter(u =>
            u.userName.toLowerCase().includes(search) ||
            (u.emailAddress && u.emailAddress.toLowerCase().includes(search)) ||
            (u.fullName && u.fullName.toLowerCase().includes(search))
        );
    }

    public onAddClick() {
        this.isNew = true;
        this.editUser = new EditUserModel();
    }

    public onEditClick(user: IUserDto) {
        this.isNew = false;
        const model = new EditUserModel();
        model.userId = user.userId;
        model.userName = user.userName;
        model.email = user.emailAddress || '';
        model.fullName = user.fullName || '';
        model.administrator = user.administrator;
        model.isActive = user.isActive;
        model.securityGroupIds = [...(user.securityGroupIds || [])];
        this.editUser = model;
    }

    public onDeleteClick(user: IUserDto) {
        this.deleteConfirmUser = user;
    }

    public cancelDelete() {
        this.deleteConfirmUser = null;
    }

    public toggleGroup(groupId: number) {
        if (!this.editUser) return;
        const ids = this.editUser.securityGroupIds;
        const idx = ids.indexOf(groupId);
        if (idx >= 0) {
            ids.splice(idx, 1);
        } else {
            ids.push(groupId);
        }
    }

    public async save() {
        if (!this.editUser) return;
        const request: ISaveUserRequest = {
            userId: this.editUser.userId,
            userName: this.editUser.userName,
            fullName: this.editUser.fullName,
            emailAddress: this.editUser.email,
            administrator: this.editUser.administrator,
            isActive: this.editUser.isActive,
            securityGroupIds: this.editUser.securityGroupIds,
        };
        await this.taskRunner.run(async () => {
            await this.apiClient.saveUser(request);
            runInAction(() => {
                this.editUser = null;
            });
            this.notifications.addSuccess("User", "Saved successfully.");
            await this.loadData();
        });
    }

    public async confirmDelete() {
        if (!this.deleteConfirmUser) return;
        const userId = this.deleteConfirmUser.userId;
        await this.taskRunner.run(async () => {
            await this.apiClient.deleteUser(userId);
            runInAction(() => {
                this.deleteConfirmUser = null;
            });
            this.notifications.addSuccess("User", "Deleted successfully.");
            await this.loadData();
        });
    }
}
