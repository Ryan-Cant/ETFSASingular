import { Attributes, ModelBase, NeoModel, Utils, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class Investor extends ModelBase {

    public investorID: number = 0;

    public guid: string = Utils.emptyGuid();

    public firstName: string = "";

    public surname: string = "";

    public emailAddress: string = "";

    public otpMethod: number = 0;

    public cellNo: string = "";

    public idNo: string = "";

    public birthDate: Date | null = null;

    public investorTypeID: number = 0;

    public taxNumber: string = "";

    public countryID: number = 0;

    public provinceID: number = 0;

    public addressLine1: string = "";

    public addressLine2: string = "";

    public city: string = "";

    public suburb: string = "";

    public postalCode: string = "";

    public investorStatusID: number = 0;

    public investorFICAStatusIdentity: number = 0;

    public identityStatusReason: string = "";

    public investorFICAStatusAddress: number = 0;

    public addressStatusReason: string = "";

    public investorBankDetailStatus: number = 0;

    public bankDetailStatusReason: string = "";

    public bankID: number = 0;

    public accountNo: string = "";

    public bankAccountTypeID: number = 0;

    public branchCode: string = "";

    public bankDetailAuthorisedDate: Date | null = null;

    public hideTour: boolean = false;

    public investorFICAStatusTaxNumber: number = 0;

    public taxStatusReason: string = "";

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