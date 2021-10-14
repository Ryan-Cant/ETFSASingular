import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class PaymentMethod extends ModelBase {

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