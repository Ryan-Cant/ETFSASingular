import { Data } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../../Services/AppService';

export interface IMaintenanceApiClient {
    lookup(entitySlug: string): AxiosPromise<Array<Record<string, unknown>>>;
    save(entitySlug: string, data: Record<string, unknown>): AxiosPromise<Record<string, unknown>>;
    remove(entitySlug: string, id: number): AxiosPromise;
}

@injectable()
export default class MaintenanceApiClient extends Data.ApiClientBase implements IMaintenanceApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/maintenance`);
    }

    public lookup(entitySlug: string): AxiosPromise<Array<Record<string, unknown>>> {
        return this.axios.post(`${this.apiPath}/${entitySlug}/lookup`, {});
    }

    public save(entitySlug: string, data: Record<string, unknown>): AxiosPromise<Record<string, unknown>> {
        return this.axios.post(`${this.apiPath}/${entitySlug}`, data);
    }

    public remove(entitySlug: string, id: number): AxiosPromise {
        return this.axios.delete(`${this.apiPath}/${entitySlug}/${id}`);
    }
}
