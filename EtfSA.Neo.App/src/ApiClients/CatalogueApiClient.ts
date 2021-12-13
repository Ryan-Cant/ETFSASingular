import { Data } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import { AppService, Types } from '../Services/AppService';
import PortfolioCatalogue from '../Models/Catalogue/PortfolioCatalogue';

export interface ICatalogueApiClient {

    /** 
     * Gets data used on the portfolio pages.
     */
    getPortfolioCatalogue(): Promise<PortfolioCatalogue>;

    // Client only properties / methods
}

@injectable()
export default class CatalogueApiClient extends Data.ApiClientBase implements ICatalogueApiClient {

    constructor (config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/catalogue`);
    }

    public async getPortfolioCatalogue(): Promise<PortfolioCatalogue> {

        const result = await this.axios.get(`${this.apiPath}/portfolio-catalogue`);
        return PortfolioCatalogue.fromJSObject<PortfolioCatalogue>(result.data);
    }

    // Client only properties / methods
}