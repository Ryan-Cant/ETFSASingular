import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { DocumentTypes } from '../../Models/Registration/Enums/DocumentTypes';
import APIResponse from '../../Models/APIResponse';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import { IDType } from '../../Models/Registration/Enums/IDType';

export interface IIdentificationComponentProps {
    viewModel: IdentificationComponentVM;
    registerVM: RegisterVM;
}

@injectable()
@NeoModel
export class IdentificationComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public selectedIDType: IDType | null = null;

    public allowedExtensions: string[] = [".jpeg", ".pdf",];

    public documentIDUploaded: boolean = false;

    public documentCardFrontUploaded: boolean = false;

    public documentCardFrontUploadedID: number = 0;

    public documentCardBackUploaded: boolean = false;

    public documentCardBackUploadedID: number = 0;

    public idNo: string = ""

    public idType: number = 0

    public setIDType() {
        if (this.selectedIDType === IDType['ID Book']) {
            this.idType = DocumentTypes.IDBook;
        } else if (this.selectedIDType === IDType.IDCard) {
            this.idType = DocumentTypes.IDCard;
        } else if (this.selectedIDType === IDType.Passport) {
            this.idType = DocumentTypes.Passport;
        }
    }

}

@observer
export default class IdentificationComponent extends React.Component<IIdentificationComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.Identification
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Political Sensitivity"
        this.appLayout.CurrentRegistrationStateString = "Identification"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    private afterUpload(APIResponse: APIResponse) {
        if (APIResponse.success && this.props.viewModel.selectedIDType !== IDType.IDCard) {
                this.props.viewModel.documentIDUploaded = true;
                var Msg = "You have successfully uploaded your " + (this.props.viewModel.selectedIDType === IDType['ID Book'] ? "ID Book" : "Passport");
                NotifyUtils.addSuccess("Success", Msg, NotificationDuration.Standard);
                this.props.registerVM.registerParams.registrationState = RegistrationState.PoliticalSensitivity;
        }
    };

    private afterUploadFrontCard(APIResponse: APIResponse) {
        if (APIResponse.success && this.props.viewModel.selectedIDType === IDType.IDCard) {
                this.props.viewModel.documentCardFrontUploaded = true;
                this.props.viewModel.documentCardFrontUploadedID = parseInt(APIResponse.additionalData);
                if (this.props.viewModel.documentCardFrontUploaded && this.props.viewModel.documentCardBackUploaded) {
                    this.combineIDCards()
                }
        }
    }

    private afterUploadBackCard(APIResponse: APIResponse) {
        if (APIResponse.success && this.props.viewModel.selectedIDType === IDType.IDCard) {
                this.props.viewModel.documentCardBackUploaded = true;
                this.props.viewModel.documentCardBackUploadedID = parseInt(APIResponse.additionalData)
                if (this.props.viewModel.documentCardFrontUploaded && this.props.viewModel.documentCardBackUploaded) {
                    this.combineIDCards()
                }
        }
    }

    private async combineIDCards() {
        this.props.viewModel.taskRunner.run("Combining ID Cards", async () => {
            var response = await this.props.viewModel.documentApiClient.combineIDCardDocuments(this.props.viewModel.documentCardFrontUploadedID, this.props.viewModel.documentCardBackUploadedID)
            if (response.data.success) {
                NotifyUtils.addSuccess("Success", "You have successfully uploaded and combined your ID cards", NotificationDuration.Standard)
                this.props.registerVM.registerParams.registrationState = RegistrationState.PoliticalSensitivity;
            };
        });
    }

    public render() {

        const viewModel = this.props.viewModel;

        return (
            <div>
                <section>
                    <div className="upload-id">
                        <Neo.Card title="Upload your ID" hidden={this.props.viewModel.documentIDUploaded || (this.props.viewModel.documentCardFrontUploaded && this.props.viewModel.documentCardBackUploaded)} >
                            <Neo.GridLayout md={1} lg={1}  >
                                <Neo.FormGroupInline bind={viewModel.meta.selectedIDType} suppressLabel={true} onChange={viewModel.setIDType.bind(this)} radioList={{ enumType: IDType }} />
                                <Neo.FormGroup hidden={viewModel.selectedIDType === null} bind={viewModel.meta.idNo} label={viewModel.selectedIDType === IDType.Passport ? "Passport Number" : "ID Number"} />
                            </Neo.GridLayout>

                            <Neo.Card hidden={viewModel.selectedIDType === null || viewModel.selectedIDType === IDType.IDCard || viewModel.idNo.length === 0} title={viewModel.selectedIDType === IDType.IDBook ? "ID Book" : "Passport"}  >

                                <Neo.FileContext
                                    uploadEndpoint={viewModel.documentApiClient.getDocumentUploadUrl()}
                                    additionalData={{
                                        "IDNo": viewModel.idNo,
                                        "IDType": viewModel.selectedIDType === IDType.IDBook ? DocumentTypes.IDBook : DocumentTypes.Passport
                                    }}
                                    afterUpload={this.afterUpload.bind(this)}
                                    allowedExtensions={viewModel.allowedExtensions}
                                    taskRunnerLoadingText={"Uploading ID"}
                                >
                                    <Neo.FileDropArea>
                                        <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                        <p className="upload-text">Drag your file here or browse to upload.</p>
                                        <p className="file-type-text">Jpeg or pdf</p>
                                        <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                    </Neo.FileDropArea>
                                </Neo.FileContext>

                            </Neo.Card>

                            <Neo.Card title="Front of your Card" hidden={viewModel.selectedIDType === null || viewModel.selectedIDType !== IDType.IDCard || viewModel.documentCardFrontUploadedID !== 0 || viewModel.idNo.length === 0} >
                                <Neo.FileContext
                                    uploadEndpoint={this.props.viewModel.documentApiClient.getDocumentUploadUrl()}
                                    afterUpload={this.afterUploadFrontCard.bind(this)}
                                    additionalData={{
                                        "IDNo": viewModel.idNo,
                                        "IDType": DocumentTypes.IDCard
                                    }}
                                    allowedExtensions={viewModel.allowedExtensions}>
                                    <Neo.FileDropArea>
                                        <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                        <p className="upload-text">Drag the front of your card here or browse to upload.</p>
                                        <p className="file-type-text">Jpeg or pdf</p>
                                        <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                    </Neo.FileDropArea>
                                </Neo.FileContext>
                            </Neo.Card>

                            <Neo.Card title="Back of your Card" hidden={viewModel.selectedIDType === null || viewModel.selectedIDType !== IDType.IDCard || viewModel.documentCardBackUploadedID !== 0 || viewModel.idNo.length === 0} >
                                <Neo.FileContext
                                    uploadEndpoint={this.props.viewModel.documentApiClient.getDocumentUploadUrl()}
                                    afterUpload={this.afterUploadBackCard.bind(this)}
                                    additionalData={{
                                        "IDNo": viewModel.idNo,
                                        "IDType": DocumentTypes.IDCard
                                    }}
                                    allowedExtensions={viewModel.allowedExtensions}>
                                    <Neo.FileDropArea>
                                        <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                        <p className="upload-text">Drag the back of your card here or browse to upload.</p>
                                        <p className="file-type-text">Jpeg or pdf</p>
                                        <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                    </Neo.FileDropArea>
                                </Neo.FileContext>
                            </Neo.Card>

                        </Neo.Card>
                        <div>
                        </div>
                    </div>
                </section>
            </div>
        );
    }
}
