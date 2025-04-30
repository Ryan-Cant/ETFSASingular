import { NeoModel, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class TradeType extends APIModelBase {

    public tradeTypeID: number = 0;

    public tradeTypeName: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.tradeTypeName) {
            return "New trade type";
        } else {
            return this.tradeTypeName;
        }
    }
}