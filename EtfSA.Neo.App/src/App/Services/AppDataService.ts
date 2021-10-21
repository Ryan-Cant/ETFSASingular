import { Data } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import { AppService, Types } from '../../App/Services/AppService';


export enum LifeTime {
    Short = 30,
    Long = 240
}

@injectable()
export class AppDataService extends Data.CachedDataService {

    constructor(
        appDataCache = AppService.get(Types.Services.AppDataCache),
        private provinceApi = AppService.get(Types.ApiClients.ProvinceApiClient)) {
        super(appDataCache);
     }

    public provinces = this.register(this.provinceApi.getProvinceList, LifeTime.Long);

}