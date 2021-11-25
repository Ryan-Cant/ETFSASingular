import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { Data, ITaskRunner, List, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../../Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../../Models/Registration/Enums/RegistrationState';
// eslint-disable-next-line
import APIResponse from '../../../Models/APIResponse';
import InvestorTaxDetail from '../../../Models/Base/InvestorTaxDetail';
import { YesNo } from '../../../Models/Registration/Enums/YesNo';
import { NotificationDuration } from '../../../Models/Enums/NotificationDuration';
import InvestorForeignTax from '../../../Models/Base/InvestorForeignTax';

export interface ITaxDetailsComponentProps {
    taskRunner: ITaskRunner;
    onRegisterStateChange: (state: RegistrationState) => void;
}

@injectable()
@NeoModel
export class TaxDetailsComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public countryApiClient = AppService.get(Types.ApiClients.CountryApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public allowedExtensions: string[] = [".jpg", ".jpeg", ".pdf",];

    public investorTaxDetail = new InvestorTaxDetail();

    public investorForeignTaxList = new List(InvestorForeignTax);

    public countryList = new Data.ApiClientDataSource(this.countryApiClient.getCountryList);

    public yesNoLocalSelection: YesNo | null = null;

    public yesNoForeignSelection: YesNo | null = null;

    public sarsIssuedDocumentUploaded: boolean = false;

    initialise() {
    }

    removeForeignTaxItem(item: InvestorForeignTax) {
        this.investorForeignTaxList.remove(item);

        if (this.investorForeignTaxList.length === 0) {
            this.yesNoForeignSelection = YesNo.No;
        }
    }
}

@observer
export default class TaxDetailsComponent extends React.Component<ITaxDetailsComponentProps> {

    private viewModel = new TaxDetailsComponentVM();

    afterUpload(APIResponse: APIResponse) {
        if (APIResponse.success) {
            this.viewModel.sarsIssuedDocumentUploaded = true;
            NotifyUtils.addSuccess("Tax Details", "You have successfully uploaded your tax details document", NotificationDuration.Standard);
        }
    }

    addForeignTax() {
        if (this.viewModel.yesNoForeignSelection === YesNo.Yes) {
            this.viewModel.investorForeignTaxList.addNew();
        } else {
            this.viewModel.investorForeignTaxList = new List(InvestorForeignTax);
        }
    }

    addLocalTax() {
        this.viewModel.investorTaxDetail.isRegisteredForLocalTax = this.viewModel.yesNoLocalSelection === YesNo.Yes;
        if (!this.viewModel.investorTaxDetail.isRegisteredForLocalTax) {
            this.viewModel.investorTaxDetail.taxNumber = "";
        }
    }

    private async uploadTaxDetails() {
        this.viewModel.taskRunner.run("Updating investor tax details", async () => {
            this.viewModel.investorTaxDetail.investorForeignTaxes = this.viewModel.investorForeignTaxList;
            var response = await this.viewModel.investorApiClient.updateInvestorTaxDetail(this.viewModel.investorTaxDetail.toJSObject());
            if (response.data.success) {
                NotifyUtils.addSuccess("Tax Details", "You have successfully updated your tax details", NotificationDuration.Standard)
                this.props.onRegisterStateChange(RegistrationState.Mandate);
            }
        });
    }

    disableNextStep() {
        if (!this.viewModel.yesNoLocalSelection || !this.viewModel.yesNoForeignSelection) {
            return true;
        } else if (this.viewModel.yesNoLocalSelection === YesNo.Yes && (!this.viewModel.investorTaxDetail.isValid || !this.viewModel.sarsIssuedDocumentUploaded)) {
            return true;
        } else if (this.viewModel.yesNoForeignSelection === YesNo.Yes && !this.viewModel.investorForeignTaxList.isValid){
            return true;
        }
        return false
    }

    public render() {

        const viewModel = this.viewModel;
        return (
            <div>
                <section>
                    <div className="tax-details">
                        <Neo.Card title="Your tax details" className={"investor-local-tax-details"} >
                            <Neo.GridLayout md={1} lg={1}  >
                                <Neo.FormGroup bind={viewModel.meta.yesNoLocalSelection} onChange={this.addLocalTax.bind(this)} label={"Are you registered for tax"} radioList={{ enumType: YesNo }} />
                                <Neo.FormGroup bind={viewModel.investorTaxDetail.meta.taxNumber} hidden={this.viewModel.yesNoLocalSelection === null || this.viewModel.yesNoLocalSelection === YesNo.No}></Neo.FormGroup>
                                <div hidden={this.viewModel.yesNoLocalSelection === null || this.viewModel.yesNoLocalSelection === YesNo.No}>
                                    <Neo.FileContext
                                        uploadEndpoint={viewModel.documentApiClient.getTaxDetailsDocumentURL()}
                                        afterUpload={this.afterUpload.bind(this)}
                                        allowedExtensions={viewModel.allowedExtensions}
                                        taskRunnerLoadingText={"Uploading Tax Document"}
                                    >
                                        <Neo.FileDropArea>
                                            <Neo.FileUploadButton className="upload-icon"></Neo.FileUploadButton>
                                            <p className="upload-text">Drag your file here or browse to {!viewModel.sarsIssuedDocumentUploaded ? "upload" : "update"}.</p>
                                            <p className="file-type-text">Jpeg or pdf</p>
                                            <Neo.FileUploadProgress variant={"dark"} type={"animated"} reversed />
                                        </Neo.FileDropArea>
                                    </Neo.FileContext>
                                </div>

                            </Neo.GridLayout>
                        </Neo.Card>

                        <hr />

                        <h4 className="mt-4">Are you a resident for tax purposes anywhere other than South Africa?</h4>
                        
                        <Neo.FormGroup bind={viewModel.meta.yesNoForeignSelection} suppressLabel={true} radioList={{ enumType: YesNo }} onChange={this.addForeignTax.bind(this)} />

                        <div className="additional-tax-countries mt-3" hidden={viewModel.yesNoForeignSelection !== YesNo.Yes}>
                            
                            {viewModel.investorForeignTaxList.map((taxInfo, index) => (
                                <div>
                                    <Neo.FormGroup bind={taxInfo.meta.countryID} select={{ itemSource: viewModel.countryList }} />
                                    <Neo.FormGroup bind={taxInfo.meta.taxNumber} />
                                    {index > 0 && 
                                        <div className="mb-3">
                                            <a href="/" onClick={e => { viewModel.removeForeignTaxItem(taxInfo); e.preventDefault() }}>
                                                REMOVE
                                            </a>
                                        </div>}
                                </div>
                            ))}
                            <div className="my-3 text-right">
                                <a href="/" onClick={e => { viewModel.investorForeignTaxList.addNew(); e.preventDefault() }}>
                                    ADD ANOTHER COUNTRY
                                </a>
                            </div>
                        </div>

                        <div className="my-4">
                            <Neo.Button className="NextStep" onClick={this.uploadTaxDetails.bind(this)} disabled={this.disableNextStep()}>NEXT STEP</Neo.Button>
                        </div>

                    </div>
                </section >
            </div >
        );
    }
}


