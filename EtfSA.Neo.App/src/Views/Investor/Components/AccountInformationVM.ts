import {  NeoModel } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import InvestorBankDetail from "../../../Models/Base/InvestorBankDetail";
import Investor from "../../../Models/Registration/Investor";
import { AppService, Types } from "../../../Services/AppService";

export enum InfoPanelView {
    Identity = 1,
    Address = 2,
    BankDetails = 3,
    AdditionalBankDetails = 4,
    TaxDetails = 5,
}

@NeoModel
export default class AccountInformationVM extends Views.ViewModelBase {

    constructor(public readonly investorId: number,
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient)) {
        super();
    }

    public selectedView: InfoPanelView | null = null;

    public showAccountInformationPanel = false;

    public async showInfoPanel(view: InfoPanelView | null) {
        this.selectedView = view;

        if (!this.investor) {
            const result = await this.taskRunner.waitFor(this.investorApiClient.getInvestor());
            this.investor = Investor.fromJSObject<Investor>(result.data);
        }

        this.showAccountInformationPanel = true;
    }

    public investor: Investor | null = null;

    public editBankDetail: InvestorBankDetail | null = null;

    public saveBankDetail() {
        
    }
}