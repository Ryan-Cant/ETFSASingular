import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { Data, List, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import APIResponse from '../../Models/APIResponse';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import MaintenanceDocType from '../../Models/Base/MaintenanceDocType';
import { MaintenanceDocumentType } from '../../Models/Base/Enums/MaintenanceDocumentType';
import { DisplayMode } from '@singularsystems/neo-core/dist/Validation';
import InvestorTaxDetail from '../../Models/Base/InvestorTaxDetail';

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

    public investorBankDetail = new InvestorTaxDetail();

    public addForeignTaxDetails: boolean = false;

    public countryList = new Data.ApiClientDataSource(this.countryApiClient.getCountryList);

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
        }
    }

    public render() {

        const viewModel = this.props.viewModel;
        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card title="Your tax details" className={"proof-of-residence"} >
                                <Neo.GridLayout md={1} lg={1}  >
                                    </Neo.GridLayout>
                        </Neo.Card>

                        {/* <Neo.Card title="Adding a 3rd party bank account for debit orders" hidden={!this.props.viewModel.addThirdPartyDetails}>
                            <Neo.Form validationDisplayMode={DisplayMode.Always} >
                            </Neo.Form>
                        </Neo.Card> */}

                    </div>
                </section>
            </div >
        );
    }
}


