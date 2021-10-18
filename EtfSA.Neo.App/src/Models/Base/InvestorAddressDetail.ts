import { Attributes, NeoModel, Validation } from '@singularsystems/neo-core';
import { Required } from '@singularsystems/neo-core/dist/Validation/Decorators';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class InvestorAddressDetail extends APIModelBase {

    @Required()
    public countryID: number = 0;

    @Required()
    public provinceID: number = 0;

    @Required()
    public addressLine1: string = "";

    @Required()
    public addressLine2: string = "";

    @Required()
    public addressLine3: string = "";

    @Required()
    public city: string = "";

    @Required()
    public suburb: string = "";

    @Required()
    @Attributes.Integer()
    public postalCode: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(iad => iad.provinceID === 0, "A province is required")
    }

    public toString(): string {
        if (this.isNew || !this.addressLine1) {
            return "New investor address detail";
        } else {
            return this.addressLine1;
        }
    }
}