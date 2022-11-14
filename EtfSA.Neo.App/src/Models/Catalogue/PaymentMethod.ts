import { NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';

@NeoModel
export default class PaymentMethod extends ApiModelBase {

    public paymentMethodID: number = 0;

    public paymentMethodName: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.paymentMethodName) {
            return "New payment method";
        } else {
            return this.paymentMethodName;
        }
    }
}