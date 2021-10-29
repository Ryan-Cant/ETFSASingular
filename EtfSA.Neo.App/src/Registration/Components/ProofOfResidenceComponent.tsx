import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { Data, ITaskRunner, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
// eslint-disable-next-line
import APIResponse from '../../Models/APIResponse';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import InvestorAddressDetail from '../../Models/Base/InvestorAddressDetail';
import { StaticDataSource } from '@singularsystems/neo-core/dist/Data';

export interface IProofOfResidenceComponentProps {
    taskRunner: ITaskRunner;
    onRegisterStateChange: (state: RegistrationState) => void
}

@injectable()
@NeoModel
export class ProofOfResidenceComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public provinceApiClient = AppService.get(Types.ApiClients.ProvinceApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public investorAddressDetail = new InvestorAddressDetail();

    public allowedExtensions: string[] = [".jpeg", ".pdf",];

    public proofOfAddressUploaded: boolean = false;

    public provinceList = new Data.ApiClientDataSource(this.provinceApiClient.getProvinceList);

    initialise() {
        this.taskRunner.run("Fetching investor address details", async () => {
            var response = await this.investorApiClient.fetchInvestorAddressDetail()
            if (response) {
                this.investorAddressDetail.set(response.data);
            }
        })
    }
}


@observer
export default class ProofOfResidenceComponent extends React.Component<IProofOfResidenceComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    private viewModel = new ProofOfResidenceComponentVM();
    
    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.ProofOfResidence
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Bank details"
        this.appLayout.CurrentRegistrationStateString = "Proof of residence"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    afterUpload(APIResponse: APIResponse) {
        if (APIResponse.success) {
            this.viewModel.proofOfAddressUploaded = true;
            console.log(this.viewModel.investorAddressDetail.isValid)
            NotifyUtils.addSuccess("Success", "You have successfully uploaded your proof of address document", NotificationDuration.Standard);
        }
    }

    updateInvestorAddress() {
        this.viewModel.taskRunner.run("Updating investor address details", async () => {
            var response = await this.viewModel.investorApiClient.updateInvestorAddressDetail(this.viewModel.investorAddressDetail.toJSObject())
            if (response.data.success) {
                this.viewModel.notifications.addSuccess("Address Details", "Your address details have been successfully updated", NotificationDuration.Standard);
                this.props.onRegisterStateChange(RegistrationState.BankDetails)
            }
        })
    }

    public render() {

        const viewModel = this.viewModel;
        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card title="Your proof of residence" className={"proof-of-residence"} >
                            <Neo.GridLayout md={1} lg={1}  >
                                <Neo.FormGroup bind={viewModel.investorAddressDetail.meta.addressLine1} label={"Building or complex"} />
                                <Neo.FormGroup bind={viewModel.investorAddressDetail.meta.addressLine2} label={"Street address 1"} />
                                <Neo.FormGroup bind={viewModel.investorAddressDetail.meta.addressLine3} label={"Street address 2"} />
                                <Neo.FormGroup bind={viewModel.investorAddressDetail.meta.suburb} />
                                <Neo.FormGroup bind={viewModel.investorAddressDetail.meta.city} />
                            </Neo.GridLayout>
                            <Neo.GridLayout md={2} lg={2}  >
                                <Neo.FormGroup bind={viewModel.investorAddressDetail.meta.provinceID} select={{ itemSource: this.viewModel.provinceList }} />
                                <Neo.FormGroup bind={viewModel.investorAddressDetail.meta.postalCode} maxLength={10} />
                            </Neo.GridLayout>
                        </Neo.Card>

                        <Neo.Card title="Proof of address" className="upload-proof-of-address">
                            <Neo.FileContext
                                uploadEndpoint={viewModel.documentApiClient.getDocumentProofOfAddressUploadUrl()}
                                afterUpload={this.afterUpload.bind(this)}
                                allowedExtensions={viewModel.allowedExtensions}
                                taskRunnerLoadingText={"Uploading Proof of Address"}
                            >
                                <Neo.FileDropArea>
                                    <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                    <p className="upload-text">Drag your file here or browse to {!viewModel.proofOfAddressUploaded ? "upload" : "update"}.</p>
                                    <p className="file-type-text">Jpeg or pdf</p>
                                    <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                </Neo.FileDropArea>
                            </Neo.FileContext>

                            <div className="col-md-8">
                                <Neo.Button className="NextStep" onClick={this.updateInvestorAddress.bind(this)} disabled={!viewModel.investorAddressDetail.isValid || !viewModel.proofOfAddressUploaded} >Next Step</Neo.Button>
                            </div>
                        </Neo.Card>
                    </div>
                </section>
            </div >
        );
    }
}
