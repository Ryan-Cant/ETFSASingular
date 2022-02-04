import { FileUtils, NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { InfoPanelController } from '../../App/Components/InfoPanel';
import AppInvestorData from '../../Models/Investors/AppInvestorData';
import StatementCriteria from '../../Models/Portfolio/StatementCriteria';
import { AppService, Types } from '../../Services/AppService';

@NeoModel
export default class DocumentPanelVM extends Views.ViewModelBase {

    constructor(
        public readonly appInvestorData: AppInvestorData,
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private statementApiClient = AppService.get(Types.ApiClients.StatementApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications)) {

        super(taskRunner);
    }

    public panelController = new InfoPanelController();

    public statementCriteria = new StatementCriteria();

    public statementTask = AppService.get(Types.Neo.TaskRunner);

    public async initialise() {

    }

    public viewTaxCertificate() {
        this.panelController.forward("TaxCertificate");
    }

    public beginViewStatement() {
        if (this.appInvestorData.investor?.portfolioList.length === 1) {
            this.statementCriteria.portfolioTypeId = this.appInvestorData.investor.portfolioList[0].portfolioTypeID;
        }
        this.panelController.forward("Statement");
    }

    public async downloadStatement() {
        const response = await this.statementTask.waitFor(this.statementApiClient.getStatementDocument(this.statementCriteria.toQueryObject()));

        FileUtils.showSaveFile(response.data, response.headers['x_filename']);
    }
}