import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../Services/AppService';
import InvestorDocument from '../Models/Investors/InvestorDocument';

export interface IInvestorDocumentApiClient {

    /**
     * This method returns the Investor document based  on the guiString passed as a parameter
     */
    getInvestorDocument(guidString: string): AxiosPromise<Blob>;

    /** 
     * Returns all Investor Documents
     */
    getTaxCertificates(): AxiosPromise<Array<Model.PlainTrackedObject<InvestorDocument>>>;

    // Client only properties / methods
}

@injectable()
export default class InvestorDocumentApiClient extends Data.ApiClientBase implements IInvestorDocumentApiClient {

    constructor (config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/investor-document`);
    }

    public getInvestorDocument(guidString: string): AxiosPromise<Blob> {
        return this.axios.get(`${this.apiPath}/GetInvestorDocument?guidString=${encodeURIComponent(guidString)}`);
    }

    public getTaxCertificates(): AxiosPromise<Array<Model.PlainTrackedObject<InvestorDocument>>> {
        return this.axios.get(`${this.apiPath}/getTaxCertificates`);
    }

    // Client only properties / methods
}