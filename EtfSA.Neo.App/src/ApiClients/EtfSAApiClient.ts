import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../App/AppTypes';
import { AppService } from '../App/Services/AppService';
import LoginDetail from '../Identity/Models/Security/LoginDetail';

export interface IEtfSAApiClient {

    doLogin(logindetail: LoginDetail): AxiosPromise<Array<Model.PlainObject<LoginDetail>>>;

}

@injectable()
export default class EtfSAApiClient extends Data.ApiClientBase implements IEtfSAApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.LoginDetailsApi.ApiPath}/LoginDetail`);
    }

    public doLogin(loginDetail: LoginDetail): AxiosPromise<Array<Model.PlainObject<LoginDetail>>> {
        return this.axios.get(`${this.apiPath}/Login/${loginDetail}`);
    }

}