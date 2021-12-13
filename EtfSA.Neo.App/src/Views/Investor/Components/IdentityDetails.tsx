import { Neo } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import React from 'react';
import UpdateIdentityCommand from '../../../Models/Investors/UpdateIdentityCommand';
import { IDType } from '../../../Models/Registration/Enums/IDType';
import { AppService, Types } from '../../../Services/AppService';

interface IIdentityDetailsProps {
    command: UpdateIdentityCommand;
}

@observer
export default class IdentityDetails extends React.Component<IIdentityDetailsProps> {

    private documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient);

    public render() {
        const { command } = this.props;

        return (
            <div className="upload-section">

                <Neo.Form>

                    <Neo.FormGroupInline bind={command.meta.idType} className="mt-4" suppressLabel radioList={{ enumType: IDType }} />
                    {command.idType !== null && 
                        <Neo.FormGroup bind={command.meta.idNo} label={command.idType === IDType.Passport ? "Passport Number" : "ID Number"} />
                    }
                    {command.idType === IDType.IDCard &&
                        <Neo.FormGroup bind={command.meta.idCardCombined} label={"Document contains both sides of ID Card"} /> 
                    }
                    
                </Neo.Form>

                {command.idType !== null &&
                    <div className="mt-4">
                        <label>{command.idType === IDType.IDBook ? "ID Book" : (command.idType === IDType.IDCard ? command.idCardCombined ? "ID Card" :  "Front of your Card" : "Passport")}</label>
                        <Neo.FileContext
                            uploadEndpoint={this.documentApiClient.getInvestorDocumentUploadUrl()}
                            afterUpload={docId => command.documentId = docId}
                            allowedExtensions={this.documentApiClient.allowedInvestorDocumentExtensions}
                            taskRunnerLoadingText={"Uploading ID"}>

                            <Neo.FileDropArea className="test">
                                <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                <p className="upload-text">
                                    Drag {command.idType === IDType.IDCard ? "the front of your card" : "your file"} here or browse to {!command.documentId ? "upload" : "update"}.
                                </p>
                                <p className="file-type-text">Jpeg or pdf</p>
                                <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                            </Neo.FileDropArea>
                        </Neo.FileContext>
                    </div>}

                {command.idType !== null && command.idType === IDType.IDCard && !command.idCardCombined &&
                    <div className="mt-4">
                        <label>Back of your Card</label>
                        <Neo.FileContext
                            uploadEndpoint={this.documentApiClient.getInvestorDocumentUploadUrl()}
                            afterUpload={docId => command.additionalDocumentId = docId}
                            allowedExtensions={this.documentApiClient.allowedInvestorDocumentExtensions}>
                            <Neo.FileDropArea>
                                <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                <p className="upload-text">Drag the back of your card here or browse to {!command.additionalDocumentId ? "upload" : "update"}.</p>
                                <p className="file-type-text">Jpeg or pdf</p>
                                <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                            </Neo.FileDropArea>
                        </Neo.FileContext>
                    </div>
                }
            </div>
        )
    }
}