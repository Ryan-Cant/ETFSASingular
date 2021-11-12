import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../AppTypes';
import { AppService } from '../App/Services/AppService';
import APIResponse from '../Models/APIResponse';
import OTPRegistrationVerification from '../Models/Security/OTPRegistrationVerification';
import Investor from '../Models/Registration/Investor';
import InvestorStatus from '../Models/Registration/InvestorStatus';
import InvestorAddressDetail from '../Models/Base/InvestorAddressDetail';
import InvestorBankDetail from '../Models/Base/InvestorBankDetail';
import InvestorTaxDetail from '../Models/Base/InvestorTaxDetail';

export interface IInvestorApiClient {

    /**
     * Method used to get the investor based on the registration Id.
     */
    fetchInvestorFromRegistration(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<Investor>>;

    /**
     * Method used to update the investor information.
     */
    updateInvestor(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<APIResponse>>;

    /**
     * Method used to update the investor's address information.
     */
     updateInvestorAddressDetail(InvestorAddressDetail: Model.PlainObject<InvestorAddressDetail>): AxiosPromise<Model.PlainObject<APIResponse>>;
     
     
    /**
     * Method used to update the investor's bank detail information.
     */
     updateInvestorBankDetail(InvestorBankDetail: Model.PlainObject<InvestorBankDetail>): AxiosPromise<Model.PlainObject<APIResponse>>;

    /**
     * Method used to update the investor's tax detail information.
     */
     updateInvestorTaxDetail(InvestorTaxDetail: Model.PlainObject<InvestorTaxDetail>): AxiosPromise<Model.PlainObject<APIResponse>>;

    /**
     * Method used to get the investor model from the DB context.
     */
    fetchInvestor(): AxiosPromise<Model.PlainObject<Investor>>;

    /**
     * Method used to get the investor address detail model from the DB context.
     */
    fetchInvestorAddressDetail(): AxiosPromise<Model.PlainObject<InvestorAddressDetail>>;

    /**
     * Method used to check the current registration state of the investor.
     */
    checkRegistrationState(InvestorId: number): AxiosPromise<Model.PlainObject<InvestorStatus>>;
}

@injectable()
export default class InvestorApiClient extends Data.ApiClientBase implements IInvestorApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}`);
    }

    public fetchInvestorFromRegistration(OTPRegistrationVerification: Model.PlainObject<OTPRegistrationVerification>): AxiosPromise<Model.PlainObject<Investor>> {
        return this.axios.get(`${this.apiPath}/Investor/FetchInvestorFromRegistration?RegistrationID=${OTPRegistrationVerification.registrationId}`);
    }

    public updateInvestor(Investor: Model.PlainObject<Investor>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.put(`${this.apiPath}/Investor/PutInvestor`, Investor)
    }

    public updateInvestorAddressDetail(InvestorAddressDetail: Model.PlainObject<InvestorAddressDetail>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.put(`${this.apiPath}/Investor/update-investor-address-details`, InvestorAddressDetail)
    }

    public updateInvestorBankDetail(InvestorBankDetail: Model.PlainObject<InvestorBankDetail>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.put(`${this.apiPath}/Investor/put-investor-bank-details`, InvestorBankDetail)
    }

    public fetchInvestor(): AxiosPromise<Model.PlainObject<Investor>> {
        return this.axios.get(`${this.apiPath}/Investor/GetInvestor`);
    }

    public fetchInvestorAddressDetail(): AxiosPromise<Model.PlainObject<InvestorAddressDetail>> {
        return this.axios.get(`${this.apiPath}/Investor/get-investor-address-details`);
    }

    public checkRegistrationState(InvestorId: number): AxiosPromise<Model.PlainObject<InvestorStatus>> {
        return this.axios.get(`${this.apiPath}/Investor/GetInvestorStatus?InvestorId=${InvestorId}`);
    }

    public updateInvestorTaxDetail(InvestorTaxDetail: Model.PlainObject<InvestorTaxDetail>): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.put(`${this.apiPath}/Investor/update-investor-tax-details`, InvestorTaxDetail)
    }
}