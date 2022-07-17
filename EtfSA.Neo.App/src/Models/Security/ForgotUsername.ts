import { Attributes, NeoModel, Rules, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../ApiModelBase';

@NeoModel
export default class ForgotUsername extends APIModelBase {

    @Rules.Required()
    @Attributes.Display("ID Number")
    public idNo: string = "";

    // Client only properties / methods

    @Attributes.NoTracking()
    public queryString: string = "";

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.queryString) {
            return "New forgot username";
        } else {
            return this.queryString;
        }
    }
}