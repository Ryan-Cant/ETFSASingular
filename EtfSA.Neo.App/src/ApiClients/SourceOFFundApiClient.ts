import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../Services/AppService';
import SourceOfFund from '../Models/Catalogue/SourceOfFunds';

export interface ISourceOFFundApiClient extends Data.IReadApiClient<SourceOfFund, string> {

    /** 
     * Returns all Portfolios for the Logged in Investor.
     */
    getSourceOfFundList(): AxiosPromise<Array<Model.PlainTrackedObject<SourceOfFund>>>;

    // Client only properties / methods
}

@injectable()
export default class SourceOFFundApiClient extends Data.ReadApiClient<SourceOfFund, string> implements ISourceOFFundApiClient {

    constructor (config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/SourceOFFund`);
    }

    public getSourceOfFundList(): AxiosPromise<Array<Model.PlainTrackedObject<SourceOfFund>>> {
        return this.axios.get(`${this.apiPath}/GetSourceOfFundList`);
    }

    // Client only properties / methods
}