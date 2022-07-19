import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../Services/AppService';
import Distribution from '../Models/Reporting/Distribution';

export interface IReportingApiClient {

    /** 
     * Returns distributions
     */
    getDistributionList(policyNumber: string): AxiosPromise<Array<Model.PlainTrackedObject<Distribution>>>;

    // Client only properties / methods
}

@injectable()
export default class ReportingApiClient extends Data.ReadApiClient<Distribution, string> implements IReportingApiClient {

    constructor (config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/reporting`);
    }

    public getDistributionList(policyNumber: string): AxiosPromise<Array<Model.PlainTrackedObject<Distribution>>> {
        return this.axios.get(`${this.apiPath}/policyNumber=${policyNumber}`);
    }

    // Client only properties / methods
}