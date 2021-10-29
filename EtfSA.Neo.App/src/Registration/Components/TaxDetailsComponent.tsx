import React from 'react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { Attributes, Data, ITaskRunner, List, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
// eslint-disable-next-line
import APIResponse from '../../Models/APIResponse';
import InvestorTaxDetail from '../../Models/Base/InvestorTaxDetail';
import { YesNo } from '../../Models/Registration/Enums/YesNo';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import InvestorForeignTax from '../../Models/Base/InvestorForeignTax';

export interface ITaxDetailsComponentProps {
    taskRunner: ITaskRunner;
    onRegisterStateChange: (state: RegistrationState) => void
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

    public allowedExtensions: string[] = [".jpeg", ".pdf",];

    public investorTaxDetail = new InvestorTaxDetail();

    public InvestorForeignTaxList = new List(InvestorForeignTax);

    public addForeignTaxDetails: boolean = false;

    public countryList = new Data.ApiClientDataSource(this.countryApiClient.getCountryList);

    public yesNoLocalSelection: YesNo | null = null;

    public yesNoForeignSelection: YesNo | null = null;

    public sarsIssuedDocumentUploaded: boolean = false;

    public index: number = 0;

    initialise() {
    }
}

@observer
export default class TaxDetailsComponent extends React.Component<ITaxDetailsComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    private viewModel = new TaxDetailsComponentVM();

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.TaxDetails
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.CurrentRegistrationStateString = "Tax details"
        this.appLayout.TotalRegistrationStateString = "Mandate"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    afterUpload(APIResponse: APIResponse) {
        if (APIResponse.success) {
            this.viewModel.sarsIssuedDocumentUploaded = true;
            NotifyUtils.addSuccess("Tax Details", "You have successfully uploaded your tax details document", NotificationDuration.Standard)
        }
    }

    addForeignTax() {
        if (this.viewModel.yesNoForeignSelection === YesNo.Yes) {
            this.viewModel.InvestorForeignTaxList.addNew();
        } else {
            this.viewModel.InvestorForeignTaxList = new List(InvestorForeignTax);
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
            this.viewModel.investorTaxDetail.investorForeignTaxes = this.viewModel.InvestorForeignTaxList;
            var response = await this.viewModel.investorApiClient.updateInvestorTaxDetail(this.viewModel.investorTaxDetail.toJSObject())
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
        } else if (this.viewModel.yesNoForeignSelection === YesNo.Yes && !this.viewModel.InvestorForeignTaxList.isValid){
            return true;
        }
        return false
    }

    setNoForeignTax() {
        if (this.viewModel.InvestorForeignTaxList.length === 0) {
            this.viewModel.yesNoForeignSelection = YesNo.No;
        }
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
                        <div className={"border-bridge"}></div>
                        <Neo.Card title="Are you a resident for tax purposes anywhere other than South Africa?" >
                            <Neo.FormGroup bind={viewModel.meta.yesNoForeignSelection} suppressLabel={true} radioList={{ enumType: YesNo }} onChange={this.addForeignTax.bind(this)} />
                            <div className="additional-tax-countries" hidden={viewModel.yesNoForeignSelection !== YesNo.Yes}>
                                <NeoGrid.Grid items={viewModel.InvestorForeignTaxList} addButton={{ text: "ADD ANOTHER COUNTRY", variant: "link", icon: "none" }}>
                                    {(item, meta) => (
                                        <NeoGrid.Row  >
                                            <Neo.Card>
                                                <p>Country</p>
                                                <NeoGrid.Column bind={meta.countryID} select={{ itemSource: viewModel.countryList }} />
                                                <NeoGrid.ButtonColumn showDelete onClick={this.setNoForeignTax.bind(this)}  />
                                            </Neo.Card>
                                            <Neo.Card>
                                                <p>Tax number</p>
                                                <NeoGrid.Column bind={meta.taxNumber} />
                                            </Neo.Card>
                                        </NeoGrid.Row>
                                    )}
                                </NeoGrid.Grid>
                            </div>
                            <div className="col-md-8">
                                <Neo.Button className="NextStep" onClick={this.uploadTaxDetails.bind(this)} disabled={this.disableNextStep()}>NEXT STEP</Neo.Button>
                            </div>
                        </Neo.Card>

                    </div>
                </section >
            </div >
        );
    }
}


