import { Data } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../AppTypes';
import { AppService } from '../Services/AppService';

import { DocumentType } from '../Models/Enums/DocumentType';

export interface IDocumentApiClient {

    /**
     * Uploads an investor document.
     * Note: This method returns the url of the api endpoint. It performs no logic.
     * @returns Status.
     */
    getInvestorDocumentUploadUrl(): string;

    getInvestorDocument(documentType: DocumentType): AxiosPromise<Blob>;

    /**
     * Method used to fetch the document from the DB
     */
    fetchDocument(DocumentId: number): string;

    /**
     * Method used to fetch the document from the DB
     */
    fetchMaintenanceDocument(MaintenanceDocTypeID: number): AxiosPromise<ArrayBuffer>;
    
    /**
     * Uploads a tax detail document.
     * Note: This method returns the url of the tax detail api endpoint. It performs no logic.
     * @returns Status.
     */
    getTaxDetailsDocumentURL(): string

    // Client only

    readonly allowedInvestorDocumentExtensions: string[];
}

@injectable()
export default class DocumentApiClient extends Data.ApiClientBase implements IDocumentApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/Document`);
    }

    public fetchDocument(DocumentID: number): string {
        return `${this.apiPath}/GetDocument?DocumentID=${DocumentID}`
    }

    public fetchMaintenanceDocument(MaintenanceDocTypeID: number): AxiosPromise<ArrayBuffer> {
        return this.axios.get(`${this.apiPath}/maintenance-document?MaintenanceDocTypeID=${MaintenanceDocTypeID}`, { responseType: "arraybuffer" })
    }

    public getInvestorDocumentUploadUrl(): string {
        return `${this.apiPath}/investor-document`;
    }

    public getInvestorDocument(documentType: DocumentType): AxiosPromise<Blob> {
        return this.axios.get(`${this.apiPath}/investor-document?documentType=${documentType}`, { responseType: "blob" });
    }

    public getTaxDetailsDocumentURL(): string {
        return `${this.apiPath}/upload-tax-detail-document`;   
    }

    // Client only

    public get allowedInvestorDocumentExtensions() {
        return [".jpg", ".jpeg", ".pdf"];
    }
}