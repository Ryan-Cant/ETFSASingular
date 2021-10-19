import { Attributes, NeoModel, Validation } from '@singularsystems/neo-core';
import { Required } from '@singularsystems/neo-core/dist/Validation/Decorators';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class InvestorAddressDetail extends APIModelBase {

    @Required()
    public countryID: number = 0;

    @Required()
    public provinceID: number = 0;

    @Required("Building or complex is required")
    public addressLine1: string = "";

    @Required("Address Line 1 is required")
    public addressLine2: string = "";

    @Required("Address Line 2 is required")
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
    }

    public toString(): string {
        if (this.isNew || !this.addressLine1) {
            return "New investor address detail";
        } else {
            return this.addressLine1;
        }
    }
}