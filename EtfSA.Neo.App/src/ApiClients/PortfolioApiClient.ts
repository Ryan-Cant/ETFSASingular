import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../AppTypes';
import { AppService } from '../App/Services/AppService';
import APIResponse from '../Models/APIResponse';
import { PortfolioSign } from '../Models/Registration/Portfolio';

export interface IPortfolioApiClient {

    /**
    * Method used to create new portfolio for an investor.
    */
    portfolioOpen(PortfolioSign: Model.PlainObject<PortfolioSign>): AxiosPromise<Model.PlainObject<APIResponse>>;

    /**
    * Method used to sign all portfolios linked to an investor.
    */
    portfolioSign(RequiresInvestmentAdvice: boolean): AxiosPromise<Model.PlainObject<APIResponse>>;
}

@injectable()
export default class PortfolioApiClient extends Data.ApiClientBase implements IPortfolioApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/portfolio`);
    }

    public portfolioOpen(PortfolioSign: Model.PlainObject<PortfolioSign>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/open-portfolio`, PortfolioSign)
    }

    public portfolioSign(RequiresInvestmentAdvice: boolean): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/sign-portfolio?RequiresInvestmentAdvice=${RequiresInvestmentAdvice}`)
    }
}