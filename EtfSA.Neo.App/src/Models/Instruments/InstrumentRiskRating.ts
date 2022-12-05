import { Attributes, NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';

@NeoModel
export default class InstrumentRiskRating extends ApiModelBase {

    public instrumentRiskRatingID: number = 0;

    @Attributes.Integer()
    public riskRating: number = 0;

    public description: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.description) {
            return "New instrument risk rating";
        } else {
            return this.description;
        }
    }
}