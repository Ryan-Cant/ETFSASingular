import { Data, Model } from '@singularsystems/neo-core';
import { AxiosPromise } from 'axios';
import { injectable } from 'inversify';
import Types from '../AppTypes';
import { AppService } from '../App/Services/AppService';
import APIResponse from '../Models/APIResponse';

export interface IDocumentApiClient {


    // /**
    //  * Uploads a document.
    //  * Note: This method returns the url of the api endpoint. It performs no logic.
    //  * @returns Status.
    //  */
    //  getDocumentUploadUrl(IDNumber: string, IDType: number): string;

         /**
     * Uploads a document.
     * Note: This method returns the url of the api endpoint. It performs no logic.
     * @returns Status.
     */
     getDocumentUploadUrl(): string;


    /**
     * Method used to fetch the document from the DB
     */
    fetchDocument(DocumentId: number): AxiosPromise<Model.PlainObject<Document>>;

        /**
     * Method used to combine both the front and back ic cards into one document
     */
    combineIDCardDocuments(IDFront: number, IDBack: number): AxiosPromise<Model.PlainObject<APIResponse>>;

}

@injectable()
export default class DocumentApiClient extends Data.ApiClientBase implements IDocumentApiClient {

    constructor(config = AppService.get(Types.Config)) {
        super(`${config.apiPath}/Document`);
    }

    public fetchDocument(DocumentId: number): AxiosPromise<Model.PlainTrackedObject<Document>> {
        return this.axios.post(`${this.apiPath}/fetch-document`, DocumentId);
    }

    // public getDocumentUploadUrl(IDNumber: string, IDType: number): string {
    //     return `${this.apiPath}/InsertIDDocument?idNumber=${encodeURIComponent(IDNumber)}&idType=${encodeURIComponent(IDType)}`;
    // }

    public getDocumentUploadUrl(): string {
        return `${this.apiPath}/insert-id-document`;
    }

    public combineIDCardDocuments(IDFront: number, IDBack: number): AxiosPromise<Model.PlainObject<APIResponse>> {
        return this.axios.get(`${this.apiPath}/combine-id-card-documents?IDFront=${IDFront}&IDBack=${IDBack}`);

    }

}