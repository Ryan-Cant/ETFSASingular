import { Data } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../../Services/AppService';

// DTOs

export interface ISystemSettingValue {
    systemSettingValueId: number;
    systemSettingId: number;
    key: string;
    value: string;
}

export interface ISystemSetting {
    systemSettingId: number;
    settingKey: string;
    description: string;
    values: ISystemSettingValue[];
}

export interface IServerProgram {
    serverProgramId: number;
    programName: string;
    info: string;
    intervalMs: number;
    activeInd: boolean;
    lastRunDate: string | null;
    nextRunDate: string | null;
}

// Interface

export interface ISaveCategoryRequest {
    settingKey: string;
    description: string;
}

export interface IUpdateProgramRequest {
    intervalMs: number;
    activeInd: boolean;
    info: string;
}

export interface IServerProgramLog {
    serverProgramLogId: number;
    serverProgramId: number;
    runDate: string;
    success: boolean;
    message: string | null;
}

export interface ISystemApiClient {
    // System Settings
    getSettings(): AxiosPromise<ISystemSetting[]>;
    getCategory(settingKey: string): AxiosPromise<ISystemSetting>;
    saveCategory(data: ISaveCategoryRequest): AxiosPromise;
    saveSettingValue(settingKey: string, key: string, value: string): AxiosPromise;
    deleteCategory(settingKey: string): AxiosPromise;
    // Service Schedule
    getPrograms(): AxiosPromise<IServerProgram[]>;
    getProgram(id: number): AxiosPromise<IServerProgram>;
    updateProgram(id: number, data: IUpdateProgramRequest): AxiosPromise;
    getProgramLogs(id: number): AxiosPromise<IServerProgramLog[]>;
}

@injectable()
export default class SystemApiClient extends Data.ApiClientBase implements ISystemApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(config.apiPath!);
    }

    // System Settings

    public getSettings(): AxiosPromise<ISystemSetting[]> {
        return this.axios.get(`${this.apiPath}/system-settings`);
    }

    public getCategory(settingKey: string): AxiosPromise<ISystemSetting> {
        return this.axios.get(`${this.apiPath}/system-settings/${settingKey}`);
    }

    public saveCategory(data: ISaveCategoryRequest): AxiosPromise {
        return this.axios.post(`${this.apiPath}/system-settings`, data);
    }

    public saveSettingValue(settingKey: string, key: string, value: string): AxiosPromise {
        return this.axios.post(`${this.apiPath}/system-settings/${settingKey}/value`, { key, value });
    }

    public deleteCategory(settingKey: string): AxiosPromise {
        return this.axios.delete(`${this.apiPath}/system-settings/${settingKey}`);
    }

    // Service Schedule

    public getPrograms(): AxiosPromise<IServerProgram[]> {
        return this.axios.get(`${this.apiPath}/service-schedule`);
    }

    public getProgram(id: number): AxiosPromise<IServerProgram> {
        return this.axios.get(`${this.apiPath}/service-schedule/${id}`);
    }

    public updateProgram(id: number, data: IUpdateProgramRequest): AxiosPromise {
        return this.axios.put(`${this.apiPath}/service-schedule/${id}`, data);
    }

    public getProgramLogs(id: number): AxiosPromise<IServerProgramLog[]> {
        return this.axios.get(`${this.apiPath}/service-schedule/${id}/logs`);
    }
}
