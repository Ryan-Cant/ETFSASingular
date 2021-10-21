import { Attributes, NeoModel, Rules, Validation } from '@singularsystems/neo-core';
import { Required } from '@singularsystems/neo-core/dist/Validation/Decorators';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class InvestorBankDetail extends APIModelBase {

    public bankID: number = 0;
    
    @Rules.Required()
    public accountNo: string = "";

    @Rules.Required()
    public bankAccountTypeID: number = 0;

    @Rules.Required()
    public branchCode: string = "";

    @Rules.Required()
    public accountName: string = "";

    public thirdPartyIDNo: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(ibd => ibd.bankID === 0, "A bank is required");
    }

    public toString(): string {
        if (this.isNew || !this.accountNo) {
            return "New investor bank detail";
        } else {
            return this.accountNo;
        }
    }
}