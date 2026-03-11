import { Data } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../../Services/AppService';

export interface IUserDto {
    userId: number;
    userName: string;
    fullName: string;
    emailAddress: string;
    administrator: boolean;
    isActive: boolean;
    securityGroupIds: number[];
}

export interface ISaveUserRequest {
    userId: number;
    userName: string;
    fullName: string;
    emailAddress: string;
    administrator: boolean;
    isActive: boolean;
    securityGroupIds: number[];
}

export interface ISecurityGroupDto {
    securityGroupId: number;
    groupName: string;
    description: string;
    roleIds: number[];
}

export interface ISaveSecurityGroupRequest {
    securityGroupId: number;
    groupName: string;
    description: string;
    roleIds: number[];
}

export interface ISecurityRoleDto {
    securityRoleId: number;
    roleName: string;
    description: string;
}

export interface IUserManagementApiClient {
    getUsers(): AxiosPromise<IUserDto[]>;
    getUser(userId: number): AxiosPromise<IUserDto>;
    saveUser(request: ISaveUserRequest): AxiosPromise<IUserDto>;
    deleteUser(userId: number): AxiosPromise;
    getRoles(): AxiosPromise<ISecurityRoleDto[]>;
    getGroups(): AxiosPromise<ISecurityGroupDto[]>;
    saveGroup(request: ISaveSecurityGroupRequest): AxiosPromise<ISecurityGroupDto>;
    deleteGroup(groupId: number): AxiosPromise;
}

@injectable()
export default class UserManagementApiClient extends Data.ApiClientBase implements IUserManagementApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/admin/user-management`);
    }

    public getUsers(): AxiosPromise<IUserDto[]> {
        return this.axios.get(`${this.apiPath}/users`);
    }

    public getUser(userId: number): AxiosPromise<IUserDto> {
        return this.axios.get(`${this.apiPath}/users/${userId}`);
    }

    public saveUser(request: ISaveUserRequest): AxiosPromise<IUserDto> {
        return this.axios.post(`${this.apiPath}/users`, request);
    }

    public deleteUser(userId: number): AxiosPromise {
        return this.axios.delete(`${this.apiPath}/users/${userId}`);
    }

    public getRoles(): AxiosPromise<ISecurityRoleDto[]> {
        return this.axios.get(`${this.apiPath}/roles`);
    }

    public getGroups(): AxiosPromise<ISecurityGroupDto[]> {
        return this.axios.get(`${this.apiPath}/groups`);
    }

    public saveGroup(request: ISaveSecurityGroupRequest): AxiosPromise<ISecurityGroupDto> {
        return this.axios.post(`${this.apiPath}/groups`, request);
    }

    public deleteGroup(groupId: number): AxiosPromise {
        return this.axios.delete(`${this.apiPath}/groups/${groupId}`);
    }
}
