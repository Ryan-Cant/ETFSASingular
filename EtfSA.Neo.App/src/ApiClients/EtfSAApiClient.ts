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

export interface IEtfSAApiClient {

    doLogin(loginDetails: Model.PlainObject<LoginDetail>): AxiosPromise<Model.PlainObject<LoginResult>>;
    doRegistration(RegisterModel: Model.PlainObject<Registration>): AxiosPromise<Model.PlainObject<APIResponse>>;
    doRegistrationOTPVerification(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>) : AxiosPromise<Model.PlainObject<APIResponse>>;
    sendNewOtp(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>) : AxiosPromise<Model.PlainObject<APIResponse>>;

}

@injectable()
export default class EtfSAApiClient extends Data.ApiClientBase implements IEtfSAApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/Security`);
    }

    public doLogin(LoginDetails: Model.PlainObject<LoginDetail>): AxiosPromise<Model.PlainObject<LoginResult>> {
        return this.axios.get(`${this.apiPath}/Login?UserName=${LoginDetails.userName}&Password=${LoginDetails.password}`);
    }

    public doRegistration(RegisterModel: Model.PlainObject<Registration>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/Register`, RegisterModel);
    }

    public doRegistrationOTPVerification(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>) : AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/CheckRegistrationOTPVerification`, OTPRegistrationVerification)
    }

    public sendNewOtp(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>) : AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.post(`${this.apiPath}/ResendOtp`, OTPRegistrationVerification)
    }
    

}