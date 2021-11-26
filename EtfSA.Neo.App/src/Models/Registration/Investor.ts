import { Attributes, NeoModel, Utils, Validation } from '@singularsystems/neo-core';
import InvestorBankDetail from '../Base/InvestorBankDetail';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class Investor extends APIModelBase {

    public investorID: number = 0;

    public guid: string = Utils.emptyGuid();

    public firstName: string = "";

    public surname: string = "";

    public emailAddress: string = "";

    @Attributes.Integer()
    public otpMethod: number = 0;

    public cellNo: string = "";

    public idNo: string = "";

    @Attributes.Date()
    public birthDate: Date | null = null;

    public investorTypeID: number = 0;

    public taxNumber: string = "";

    public countryID: number = 0;

    public provinceID: number = 0;

    public addressLine1: string = "";

    public addressLine2: string = "";

    public addressLine3: string = "";

    public city: string = "";

    public suburb: string = "";

    public postalCode: string = "";

    public investorStatusID: number = 0;

    @Attributes.Integer()
    public investorFICAStatusIdentity: number = 0;

    public identityStatusReason: string = "";

    @Attributes.Integer()
    public investorFICAStatusAddress: number = 0;

    public addressStatusReason: string = "";

    public hideTour: boolean = false;

    @Attributes.Integer()
    public investorFICAStatusTaxNumber: number = 0;

    public taxStatusReason: string = "";

    public requiresInvestmentAdvice: boolean = false;

    @Attributes.ChildObject(InvestorBankDetail)
    public primaryBankDetails: InvestorBankDetail | null = null;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.guid) {
            return "New investor";
        } else {
            return this.guid;
        }
    }
}