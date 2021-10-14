import { NeoModel, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class InvestorIDInfo extends APIModelBase {

    public idNumber: string = "";

    public idType: number = 0;

    public idName: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.idNumber) {
            return "New investor id info";
        } else {
            return this.idNumber;
        }
    }
}