import { Attributes, NeoModel, Validation } from '@singularsystems/neo-core';
import { Required } from '@singularsystems/neo-core/dist/Validation/Decorators';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class InvestorAddressDetail extends APIModelBase {

    public countryID: number = 0;

    public provinceID: number = 0;

    public addressLine1: string = "";

    @Required("Address Line 1 is required")
    public addressLine2: string = "";

    public addressLine3: string = "";

    @Required()
    public city: string = "";

    @Required()
    public suburb: string = "";

    @Required()
    @Attributes.Integer()

    @Required()
    public postalCode: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(iad => iad.provinceID === 0, "Province is required");

        rules.failWhen(iad => iad.postalCode.length > 10, "Postal code must contain 10 or less characters");
    }

    public toString(): string {
        if (this.isNew || !this.addressLine1) {
            return "New investor address detail";
        } else {
            return this.addressLine1;
        }
    }
}