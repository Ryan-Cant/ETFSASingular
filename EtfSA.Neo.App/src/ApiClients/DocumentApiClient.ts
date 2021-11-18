import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../AppTypes';
import { AppService } from '../App/Services/AppService';
import APIResponse from '../Models/APIResponse';

export interface IDocumentApiClient {

    /**
     * Uploads a document.
     * Note: This method returns the url of the api endpoint. It performs no logic.
     * @returns Status.
     */
    getDocumentUploadUrl(): string;

    /**
     * Method used to fetch the document from the DB
     */
    fetchDocument(DocumentId: number): string;

    /**
     * Method used to fetch the document from the DB
     */
    fetchMaintenanceDocument(MaintenanceDocTypeID: number): AxiosPromise<ArrayBuffer>;

    /**
     * Method used to combine both the front and back ic cards into one document
     */
    combineIDCardDocuments(IDFront: number, IDBack: number): AxiosPromise<Model.PlainObject<APIResponse>>;

    /**
     * Uploads a proof of residence document.
     * Note: This method returns the url of the proof of address api endpoint. It performs no logic.
     * @returns Status.
     */
    getDocumentProofOfAddressUploadUrl(): string;

    /**
     * Uploads a debit order authority document.
     * Note: This method returns the url of the debit order authority api endpoint. It performs no logic.
     * @returns Status.
     */
    getDebitOrderAuthorityUploadUrl(): string

    
    /**
     * Uploads a tax detail document.
     * Note: This method returns the url of the tax detail api endpoint. It performs no logic.
     * @returns Status.
     */
     getTaxDetailsDocumentURL(): string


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
        return this.axios.post(`${this.apiPath}/get-maintenance-document?MaintenanceDocTypeID=${MaintenanceDocTypeID}`, "", { responseType: "arraybuffer" })
    }

    public getDocumentUploadUrl(): string {
        return `${this.apiPath}/insert-id-document`;
    }

    public getDocumentProofOfAddressUploadUrl(): string {
        return `${this.apiPath}/upload-proof-of-address`;
    }

    public combineIDCardDocuments(IDFront: number, IDBack: number): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.get(`${this.apiPath}/combine-id-card-documents?IDFront=${IDFront}&IDBack=${IDBack}`);
    }

    public getDebitOrderAuthorityUploadUrl(): string {
        return `${this.apiPath}/upload-debit-order-authority`;
    }

    public getTaxDetailsDocumentURL(): string {
        return `${this.apiPath}/upload-tax-detail-document`;   
    }

}