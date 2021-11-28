import {  NeoModel } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import InvestorBankDetail from "../../Models/Base/InvestorBankDetail";
import { FicaStatus } from "../../Models/Enums/FicaStatus";
import { NotificationDuration } from "../../Models/Enums/NotificationDuration";
import UpdateAddressCommand from "../../Models/Investors/UpdateAddressCommand";
import UpdateIdentityCommand from "../../Models/Investors/UpdateIdentityCommand";
import Investor from "../../Models/Registration/Investor";
import { AppService, Types } from "../../Services/AppService";
import CurrentInvestorService from "../../Services/CurrentInvestorService";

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
        private investorService: CurrentInvestorService,
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications)) {
        super();
    }

    public selectedView: InfoPanelView | null = null;

    public showAccountInformationPanel = false;
    public hidingInformationPanel = false;
    
    public async showInfoPanel(view: InfoPanelView | null) {
        this.selectedView = view;

        if (!this.investor) {
            const result = await this.taskRunner.waitFor(this.investorApiClient.getInvestor());
            this.investor = Investor.fromJSObject<Investor>(result.data);
        }

        this.showAccountInformationPanel = true;
    }

    public beginHideInfoPanel() {
        this.hidingInformationPanel = true;
    }

    public endHideInfoPanel() {
        this.showAccountInformationPanel = false;
        this.hidingInformationPanel = false;
    }

    public investor: Investor | null = null;

    // Identity

    public editIdentity: UpdateIdentityCommand | null = null;

    public beginEditIdentity() {
        this.editIdentity = new UpdateIdentityCommand();
        this.editIdentity.investorId = this.investorId;
        this.beginHideInfoPanel();
    }

    public saveIdentity() {
        this.taskRunner.run(async () => {
            if (this.editIdentity) {
                await this.investorApiClient.updateInvestorIdentity(this.editIdentity.toJSObject());
                this.investor!.idNo = this.editIdentity.idNo;
                this.investor!.investorFICAStatusIdentity = FicaStatus.Pending;
                this.investorService.clearFicaStatuses();
                this.editIdentity = null;
                this.notifications.addSuccess("ID", "Your documents have been updated.", NotificationDuration.Standard);
            }
        });
    }

    // Address details

    public editAddress: UpdateAddressCommand | null = null;

    public beginEditAddress() {
        this.editAddress = new UpdateAddressCommand(this.investorId, this.investor!.addressDetails.clone());
        this.beginHideInfoPanel();
    }

    public saveAddress() {
        this.taskRunner.run(async () => {
            if (this.editAddress) {
                await this.investorApiClient.updateInvestorAddressDetail(this.editAddress.toJSObject());
                this.investor!.addressDetails = this.editAddress.addressDetail;
                this.investor!.investorFICAStatusAddress = FicaStatus.Pending;
                this.investorService.clearFicaStatuses();
                this.editAddress = null;
                this.notifications.addSuccess("Address details", "Your address has been updated.", NotificationDuration.Standard);
            }
        })
    }

    // Bank details

    public editBankDetail: InvestorBankDetail | null = null;

    public beginEditBankDetails() {
        this.editBankDetail = new InvestorBankDetail();
        this.editBankDetail.investorID = this.investorId;
        this.beginHideInfoPanel();
    }

    public saveBankDetail() {
        
    }

    // 3rd Party Bank Details

    public edit3rdPartyBankDetail: InvestorBankDetail | null = null;

    public beginEdit3rdPartyBankDetails() {
        this.edit3rdPartyBankDetail = new InvestorBankDetail();
        this.edit3rdPartyBankDetail.investorID = this.investorId;
        this.beginHideInfoPanel();
    }

    public save3rdPartyBankDetail() {
        
    }
}