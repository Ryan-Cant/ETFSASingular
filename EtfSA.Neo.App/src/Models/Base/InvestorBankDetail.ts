import { NeoModel, Rules, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';
import Bank from './Bank';

@NeoModel
export default class InvestorBankDetail extends APIModelBase {

    public bankID: number = 0;
    
    @Rules.Required()
    public accountNo: string = "";

    @Rules.Required()
    public bankAccountTypeID: number = 0;

    @Rules.Required()
    public branchCode: string = "";

    public thirdPartyFirstName: string = "";
    
    public thirdPartySurname: string = "";

    public thirdPartyIDNo: string = "";

    public documentID: number = 0;

    public ficaStatus: number = 0;

    public rejectedReason: string = "";

    // Client only properties / methods

    public isThirdParty: boolean = false;

    public setBranchCode(bank?: Bank | null) {  
        this.branchCode = bank?.defaultBranchCode ?? "";
    }

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(ibd => ibd.bankID === 0, "A bank is required");
        rules.failWhen(ibd => ibd.thirdPartyFirstName.trim() === '' && ibd.isThirdParty , "Account holder first name(s) are required")
        rules.failWhen(ibd => ibd.thirdPartySurname.trim() === '' && ibd.isThirdParty, "Account holder surname is required")
        rules.failWhen(ibd => ibd.thirdPartyIDNo.trim() === '' && ibd.isThirdParty, "ID number is required")
    }

    public toString(): string {
        if (this.isNew || !this.accountNo) {
            return "New investor bank detail";
        } else {
            return this.accountNo;
        }
    }
}