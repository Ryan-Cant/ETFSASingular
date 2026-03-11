import { Data } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../../Services/AppService';

export interface IDashboardStatsDto {
    pendingDocuments: number;
    pendingBankingAuth: number;
    pendingChanges: number;
    totalInvestors: number;
    activeInvestors: number;
    recentRegistrations: number;
}

export interface IDashboardApiClient {
    getDashboardStats(): AxiosPromise<IDashboardStatsDto>;
}

@injectable()
export default class DashboardApiClient extends Data.ApiClientBase implements IDashboardApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/admin`);
    }

    public getDashboardStats(): AxiosPromise<IDashboardStatsDto> {
        return this.axios.get(`${this.apiPath}/dashboard`);
    }
}
