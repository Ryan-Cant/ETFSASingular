import { Attributes, NeoModel, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class PoliticalSensitivity extends APIModelBase {

    public politicalSensitivityID: number = 0;

    public investorID: number = 0;

    public associatedInd: boolean = false;

    public jurisdiction: string = "";

    public duration: string = "";

    @Attributes.Integer()
    public year: number = 0;

    public position: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.jurisdiction) {
            return "New political sensitivity";
        } else {
            return this.jurisdiction;
        }
    }
}