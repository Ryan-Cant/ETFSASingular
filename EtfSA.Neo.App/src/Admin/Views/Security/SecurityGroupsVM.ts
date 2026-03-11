import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { ISecurityGroupDto, ISaveSecurityGroupRequest, ISecurityRoleDto, IUserDto, IUserManagementApiClient } from '../../ApiClients/UserManagementApiClient';
import EditSecurityGroupModel from '../../Models/EditSecurityGroupModel';
import SearchCriteriaModel from '../../Models/SearchCriteriaModel';

@NeoModel
export default class SecurityGroupsVM extends Views.ViewModelBase {

    public groups: ISecurityGroupDto[] = [];
    public roles: ISecurityRoleDto[] = [];
    public users: IUserDto[] = [];
    public editGroup: EditSecurityGroupModel | null = null;
    public isNew: boolean = false;
    public deleteConfirmGroup: ISecurityGroupDto | null = null;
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
            const [groupsResp, rolesResp, usersResp] = await Promise.all([
                this.apiClient.getGroups(),
                this.apiClient.getRoles(),
                this.apiClient.getUsers(),
            ]);
            runInAction(() => {
                this.groups = groupsResp.data;
                this.roles = rolesResp.data;
                this.users = usersResp.data;
            });
        });
    }

    public get filteredGroups(): ISecurityGroupDto[] {
        if (!this.searchCriteria.searchTerm) return this.groups;
        const search = this.searchCriteria.searchTerm.toLowerCase();
        return this.groups.filter(g =>
            g.groupName.toLowerCase().includes(search) ||
            (g.description && g.description.toLowerCase().includes(search))
        );
    }

    public getRoleCount(group: ISecurityGroupDto): number {
        return group.roleIds ? group.roleIds.length : 0;
    }

    public getUserCount(group: ISecurityGroupDto): number {
        return this.users.filter(u => u.securityGroupIds && u.securityGroupIds.includes(group.securityGroupId)).length;
    }

    public onAddClick() {
        this.isNew = true;
        this.editGroup = new EditSecurityGroupModel();
    }

    public onEditClick(group: ISecurityGroupDto) {
        this.isNew = false;
        const model = new EditSecurityGroupModel();
        model.securityGroupId = group.securityGroupId;
        model.groupName = group.groupName;
        model.description = group.description || '';
        model.roleIds = [...(group.roleIds || [])];
        this.editGroup = model;
    }

    public onDeleteClick(group: ISecurityGroupDto) {
        this.deleteConfirmGroup = group;
    }

    public cancelDelete() {
        this.deleteConfirmGroup = null;
    }

    public toggleRole(roleId: number) {
        if (!this.editGroup) return;
        const ids = this.editGroup.roleIds;
        const idx = ids.indexOf(roleId);
        if (idx >= 0) {
            ids.splice(idx, 1);
        } else {
            ids.push(roleId);
        }
    }

    public async save() {
        if (!this.editGroup) return;
        const request: ISaveSecurityGroupRequest = {
            securityGroupId: this.editGroup.securityGroupId,
            groupName: this.editGroup.groupName,
            description: this.editGroup.description,
            roleIds: this.editGroup.roleIds,
        };
        await this.taskRunner.run(async () => {
            await this.apiClient.saveGroup(request);
            runInAction(() => {
                this.editGroup = null;
            });
            this.notifications.addSuccess("Security Group", "Saved successfully.");
            await this.loadData();
        });
    }

    public async confirmDelete() {
        if (!this.deleteConfirmGroup) return;
        const groupId = this.deleteConfirmGroup.securityGroupId;
        await this.taskRunner.run(async () => {
            await this.apiClient.deleteGroup(groupId);
            runInAction(() => {
                this.deleteConfirmGroup = null;
            });
            this.notifications.addSuccess("Security Group", "Deleted successfully.");
            await this.loadData();
        });
    }
}
