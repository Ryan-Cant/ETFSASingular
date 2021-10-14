import { NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';

@NeoModel
export default class Language extends ApiModelBase {

    public languageID: number = 0;

    public languageName: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.languageName) {
            return "New language";
        } else {
            return this.languageName;
        }
    }
}