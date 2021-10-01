import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../AppTypes';
import { AppService } from '../App/Services/AppService';
import APIResponse from '../Models/APIResponse';
import OTPRegistrationVerification from '../Models/Security/OTPRegistrationVerification';
import Investor from '../Models/Registration/Investor';
import { PortfolioSign } from '../Models/Registration/Portfolio';
import InvestorStatus from '../Models/Registration/InvestorStatus';

export interface IEtfSAApiClient {

    fetchInvestorFromRegistration(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<Investor>>;
    updateInvestor(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<APIResponse>>;
    openPortfolio(PortfolioSign: Model.PlainObject<PortfolioSign>): AxiosPromise<Model.PlainObject<APIResponse>>;
    fetchInvestor(): AxiosPromise<Model.PlainObject<Investor>>;
    checkRegistrationState(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<InvestorStatus>>;
}

@injectable()
export default class EtfSAApiClient extends Data.ApiClientBase implements IEtfSAApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}`);
    }

    public fetchInvestorFromRegistration(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<Investor>> {
        return this.axios.get(`${this.apiPath}/Investor/FetchInvestorFromRegistration?RegistrationID=${OTPRegistrationVerification.registrationId}`);
    }

    public updateInvestor(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.put(`${this.apiPath}/Investor/PutInvestor`, Investor)
    }

    public openPortfolio(PortfolioSign: Model.PlainObject<PortfolioSign>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/Portfolio/PortfolioOpenAndSign`, PortfolioSign)
    }

    public fetchInvestor(): AxiosPromise<Model.PlainObject<Investor>> {
        return this.axios.get(`${this.apiPath}/Investor/GetInvestor`);
    } 
    
    public checkRegistrationState(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<InvestorStatus>> {
        return this.axios.get(`${this.apiPath}/Investor/GetInvestorStatus?InvestorId=${Investor.investorID}`);
    }
}