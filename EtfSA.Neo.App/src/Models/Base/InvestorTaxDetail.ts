import { Attributes, List, NeoModel, Rules, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../ApiModelBase';
import InvestorForeignTax from './InvestorForeignTax';

@NeoModel
export default class InvestorTaxDetail extends APIModelBase {

    @Attributes.OnChanged<InvestorTaxDetail>(c => c.validTaxNumber)
    public taxNumber: string = "";

    public investorForeignTaxes = new List(InvestorForeignTax);

    // Client only properties / methods

    @Attributes.NoTracking()
    public isForeignTaxNumber: boolean = false;

    public isRegisteredForLocalTax: boolean = false

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(ift => ift.taxNumber !== "" && ift.validTaxNumber() === false, "Invalid tax number")
        rules.failWhen(ift => ift.taxNumber.trim() === "" && ift.isRegisteredForLocalTax, "Tax number is required")
    }

    public toString(): string {
        if (this.isNew || !this.taxNumber) {
            return "New investor tax detail";
        } else {
            return this.taxNumber;
        }
    }

    public validTaxNumber() {

        if (this.taxNumber) {
            var pattern = new RegExp('^[0-3][0-9]{9}$');
            return pattern.test(this.taxNumber);
        } else {
            return true
        }
    }
}