import { Data } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import { AppService, Types } from '../../Services/AppService';

// Query DTOs

export interface IUserCommentDto {
    userCommentId: number;
    investorId: number;
    userId: number;
    callTypeId: number;
    comment: string;
    commentDate: string;
    operatorName: string;
    callTypeName: string;
}

export interface IInvestorSearchResultDto {
    investorId: number;
    firstName: string;
    lastName: string;
    idNumber: string;
    emailAddress: string;
    cellNumber: string;
    status: string;
}

export interface IInvestorHistoryDto {
    investorHistoryId: number;
    investorId: number;
    investorName: string;
    changedByName: string;
    createDateTime: string;
    changeStatus: string;
}

export interface IInvestorChangeDetailDto {
    fieldName: string;
    oldValue: string;
    newValue: string;
    hasChanged: boolean;
}

export interface IDocumentAuthorisationDto {
    investorDocumentId: number;
    investorName: string;
    documentTypeName: string;
    documentName: string;
    uploadedBy: string;
    uploadDate: string;
}

export interface IBankingDocAuthorisationDto {
    investorBankDetailDocumentId: number;
    investorName: string;
    bankName: string;
    accountNo: string;
    documentTypeName: string;
    uploadedBy: string;
}

// Command DTOs

export interface ISaveUserCommentRequest {
    userCommentId?: number;
    investorId: number;
    callTypeId: number;
    comment: string;
}

export interface IAuthoriseRejectRequest {
    id: number;
    approved: boolean;
    reason?: string;
}

export interface ICallCentreApiClient {
    // Query
    getComments(investorId: number): AxiosPromise<IUserCommentDto[]>;
    searchInvestors(term: string): AxiosPromise<IInvestorSearchResultDto[]>;
    getPendingChanges(): AxiosPromise<IInvestorHistoryDto[]>;
    getChangeDetails(investorHistoryId: number): AxiosPromise<IInvestorChangeDetailDto[]>;
    getPendingDocuments(): AxiosPromise<IDocumentAuthorisationDto[]>;
    getPendingBanking(): AxiosPromise<IBankingDocAuthorisationDto[]>;
    // Command
    saveComment(request: ISaveUserCommentRequest): AxiosPromise;
    deleteComment(id: number): AxiosPromise;
    authoriseChange(request: IAuthoriseRejectRequest): AxiosPromise;
    authoriseDocument(request: IAuthoriseRejectRequest): AxiosPromise;
    authoriseBanking(request: IAuthoriseRejectRequest): AxiosPromise;
}

@injectable()
export default class CallCentreApiClient extends Data.ApiClientBase implements ICallCentreApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/call-centre`);
    }

    // Query

    public getComments(investorId: number): AxiosPromise<IUserCommentDto[]> {
        return this.axios.get(`${this.apiPath}/comments/${investorId}`);
    }

    public searchInvestors(term: string): AxiosPromise<IInvestorSearchResultDto[]> {
        return this.axios.get(`${this.apiPath}/investors/search`, { params: { term } });
    }

    public getPendingChanges(): AxiosPromise<IInvestorHistoryDto[]> {
        return this.axios.get(`${this.apiPath}/pending-changes`);
    }

    public getChangeDetails(investorHistoryId: number): AxiosPromise<IInvestorChangeDetailDto[]> {
        return this.axios.get(`${this.apiPath}/change-details/${investorHistoryId}`);
    }

    public getPendingDocuments(): AxiosPromise<IDocumentAuthorisationDto[]> {
        return this.axios.get(`${this.apiPath}/pending-documents`);
    }

    public getPendingBanking(): AxiosPromise<IBankingDocAuthorisationDto[]> {
        return this.axios.get(`${this.apiPath}/pending-banking`);
    }

    // Command

    public saveComment(request: ISaveUserCommentRequest): AxiosPromise {
        return this.axios.post(`${this.apiPath}/comment`, request);
    }

    public deleteComment(id: number): AxiosPromise {
        return this.axios.delete(`${this.apiPath}/comment/${id}`);
    }

    public authoriseChange(request: IAuthoriseRejectRequest): AxiosPromise {
        return this.axios.post(`${this.apiPath}/authorise-change`, request);
    }

    public authoriseDocument(request: IAuthoriseRejectRequest): AxiosPromise {
        return this.axios.post(`${this.apiPath}/authorise-document`, request);
    }

    public authoriseBanking(request: IAuthoriseRejectRequest): AxiosPromise {
        return this.axios.post(`${this.apiPath}/authorise-banking`, request);
    }
}
