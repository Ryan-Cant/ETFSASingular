import React from 'react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { Data, List, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
// eslint-disable-next-line
import APIResponse from '../../Models/APIResponse';
import InvestorTaxDetail from '../../Models/Base/InvestorTaxDetail';
import { YesNo } from '../../Models/Registration/Enums/YesNo';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import InvestorForeignTax from '../../Models/Base/InvestorForeignTax';

export interface ITaxDetailsComponentProps {
    viewModel: TaxDetailsComponentVM;
    registerVM: RegisterVM;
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
            this.props.viewModel.sarsIssuedDocumentUploaded = true;
            NotifyUtils.addSuccess("Tax Details", "You have successfully uploaded your tax details document", NotificationDuration.Standard)
        }
    }

    addForeignTax() {
        if (this.props.viewModel.yesNoForeignSelection === YesNo.Yes) {
            this.props.viewModel.InvestorForeignTaxList.addNew();
        } else {
            this.props.viewModel.InvestorForeignTaxList = new List(InvestorForeignTax);
        }
    }

    addLocalTax() {
        if (this.props.viewModel.yesNoLocalSelection === YesNo.No) {
            this.props.viewModel.investorTaxDetail.taxNumber = "";
        }
    }

    private async uploadTaxDetails() {
        this.props.viewModel.taskRunner.run("Updating investor tax details", async () => {
            this.props.viewModel.investorTaxDetail.investorForeignTaxes = this.props.viewModel.InvestorForeignTaxList;
            var response = await this.props.viewModel.investorApiClient.updateInvestorTaxDetail(this.props.viewModel.investorTaxDetail.toJSObject())
            if (response.data.success) {
                NotifyUtils.addSuccess("Tax Details", "You have successfully updated your tax details", NotificationDuration.Standard)
                this.props.registerVM.registerParams.registrationState = RegistrationState.Mandate;
            }
        });
    }

    public render() {

        const viewModel = this.props.viewModel;
        return (
            <div>
                <section>
                    <div className="tax-details">
                        <Neo.Card title="Your tax details" className={"investor-local-tax-details"} >
                            <Neo.GridLayout md={1} lg={1}  >
                                <Neo.FormGroup bind={viewModel.meta.yesNoLocalSelection} onClick={this.addLocalTax.bind(this)} label={"Are you registered for tax"} radioList={{ enumType: YesNo }} />
                                <Neo.FormGroup bind={viewModel.investorTaxDetail.meta.taxNumber} hidden={this.props.viewModel.yesNoLocalSelection === null || this.props.viewModel.yesNoLocalSelection === YesNo.No}></Neo.FormGroup>
                                <div hidden={this.props.viewModel.yesNoLocalSelection === null || this.props.viewModel.yesNoLocalSelection === YesNo.No}>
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

                        <Neo.Card title="Are you a resident for tax purposes anywhere other than South Africa?" className={"investor-foreign-tax-details"}>
                            <Neo.FormGroup bind={viewModel.meta.yesNoForeignSelection} suppressLabel={true} radioList={{ enumType: YesNo }} onChange={this.addForeignTax.bind(this)} />
                            <div className="additional-tax-countries" hidden={viewModel.yesNoForeignSelection !== YesNo.Yes}>
                                <NeoGrid.Grid items={viewModel.InvestorForeignTaxList} addButton={{ text: "ADD ANOTHER COUNTRY", variant: "link", icon: "none" }}>
                                    {(item, meta) => (
                                        <NeoGrid.Row  >
                                            <Neo.Card>
                                                <p>Country</p>
                                                <NeoGrid.Column bind={meta.countryID} select={{ itemSource: viewModel.countryList }} />
                                                <NeoGrid.ButtonColumn showDelete />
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
                                <Neo.Button className="NextStep" onClick={this.uploadTaxDetails.bind(this)} disabled={!viewModel.investorTaxDetail.isValid || this.props.viewModel.yesNoLocalSelection == null || this.props.viewModel.yesNoForeignSelection == null}>NEXT STEP</Neo.Button>
                            </div>
                        </Neo.Card>

                    </div>
                </section >
            </div >
        );
    }
}


