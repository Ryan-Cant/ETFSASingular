import { NeoModel, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../ApiModelBase';

@NeoModel
export default class UpdatePassword extends APIModelBase {

    public queryString: string = "";

    public newPassword: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.queryString) {
            return "New update password";
        } else {
            return this.queryString;
        }
    }
}