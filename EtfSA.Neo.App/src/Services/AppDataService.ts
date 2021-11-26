import { Data } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import Bank from '../Models/Base/Bank';
import BankAccountType from '../Models/Base/BankAccountType';
import Province from '../Models/Base/Province';
import { AppService, Types } from './AppService';

export enum LifeTime {
    Short = 30,
    Long = 240
}

@injectable()
export class AppDataService extends Data.CachedDataService {

    // TODO: Consider combining all maintenance data into one controller / api client.

    constructor(
        private provinceApiClient = AppService.get(Types.ApiClients.ProvinceApiClient),
        private bankApiClient = AppService.get(Types.ApiClients.BankApiClient),
        private bankAccountTypeApiClient = AppService.get(Types.ApiClients.BankAccountTypeApiClient)) {
        super();
    }

    public provinces = this.registerList(Province, this.provinceApiClient.getProvinceList, LifeTime.Long);

    public banks = this.registerList(Bank, this.bankApiClient.getBankList, LifeTime.Long);

    public bankAccountTypes = this.registerList(BankAccountType, this.bankAccountTypeApiClient.getBankAccountTypeList, LifeTime.Long);
}