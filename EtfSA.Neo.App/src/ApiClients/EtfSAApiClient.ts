import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../App/AppTypes';
import { AppService } from '../App/Services/AppService';
import LoginDetail from '../Identity/Models/Security/LoginDetail';
import LoginResult from '../Identity/Models/Security/LoginResult';

export interface IEtfSAApiClient {

    doLogin(loginDetails: Model.PlainObject<LoginDetail>): AxiosPromise<Model.PlainObject<LoginResult>>;

}

@injectable()
export default class EtfSAApiClient extends Data.ApiClientBase implements IEtfSAApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/Security`);
    }

    public doLogin(LoginDetails: Model.PlainObject<LoginDetail>): AxiosPromise<Model.PlainObject<LoginResult>> {
        console.log(`${this.apiPath}/Login/${LoginDetails}`);
        return this.axios.get(`${this.apiPath}/Login?UserName=${LoginDetails.userName}&Password=${LoginDetails.password}`);
    }
    

}