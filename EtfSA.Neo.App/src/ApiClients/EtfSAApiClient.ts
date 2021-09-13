import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../App/AppTypes';
import { AppService } from '../App/Services/AppService';
import APIResponse from '../Identity/Models/Security/APIResponse';
import LoginDetail from '../Identity/Models/Security/LoginDetail';
import LoginResult from '../Identity/Models/Security/LoginResult';
import Registration from '../Registration/Models/Registration';
import OTPRegistrationVerification from '../Registration/Models/OTPRegistrationVerification';
import Investor from '../Registration/Models/Investor';
import { PortfolioSign } from '../Registration/Models/Portfolio';
import User from '../Identity/Models/Security/User';
import InvestorStatus from '../Registration/Models/InvestorStatus';

export interface IEtfSAApiClient {

    doLogin(loginDetails: Model.PlainObject<LoginDetail>): AxiosPromise<Model.PlainObject<LoginResult>>;
    doRegistration(RegisterModel: Model.PlainObject<Registration>): AxiosPromise<Model.PlainObject<APIResponse>>;
    doRegistrationOTPVerification(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<APIResponse>>;
    sendNewOtp(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<APIResponse>>;
    fetchInvestorFromRegistration(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<Investor>>;
    updateInvestor(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<APIResponse>>;
    openPortfolio(PortfolioSign: Model.PlainObject<PortfolioSign>): AxiosPromise<Model.PlainObject<APIResponse>>;
    fetchInvestor(User: Model.PlainObject<User>): AxiosPromise<Model.PlainObject<Investor>>;
    checkRegistrationState(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<InvestorStatus>>;
    checkRegistrationActivation(Token: string): AxiosPromise<Model.PlainObject<APIResponse>>;

}

@injectable()
export default class EtfSAApiClient extends Data.ApiClientBase implements IEtfSAApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}`);
    }

    public doLogin(LoginDetails: Model.PlainObject<LoginDetail>): AxiosPromise<Model.PlainObject<LoginResult>> {
        return this.axios.post(`${this.apiPath}/Security/Login`, LoginDetails);
    }

    public doRegistration(RegisterModel: Model.PlainObject<Registration>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/Security/Register`, RegisterModel);
    }

    public doRegistrationOTPVerification(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/Security/CheckRegistrationOTPVerification`, OTPRegistrationVerification)
    }

    public sendNewOtp(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/Security/ResendOtp`, OTPRegistrationVerification)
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

    public fetchInvestor(User: Model.PlainObject<User>): AxiosPromise<Model.PlainObject<Investor>> {
        return this.axios.get(`${this.apiPath}/Investor/GetInvestor?UserId=${User.userId}`);
    } 
    
    public checkRegistrationState(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<InvestorStatus>> {
        return this.axios.get(`${this.apiPath}/Investor/GetInvestorStatus?InvestorId=${Investor.investorID}`);
    }

    public checkRegistrationActivation(Token: string): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/Security/ActivateRegistationEmail?QueryString=${Token}`);
    }
}