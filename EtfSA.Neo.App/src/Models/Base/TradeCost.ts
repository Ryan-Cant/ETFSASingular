import { Attributes, NeoModel, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';

@NeoModel
export default class TradeCost extends APIModelBase {

    @Attributes.Float()
    public strateCostPercentage: number = 0;

    @Attributes.Float()
    public strateCostMin: number = 0;

    @Attributes.Float()
    public strateCostMax: number = 0;

    @Attributes.Float()
    public investorProtectionLevy: number = 0;

    @Attributes.Float()
    public vat: number = 0;

    @Attributes.Float()
    public stt: number = 0;

    @Attributes.Float()
    public csdpCost: number = 0;

    @Attributes.Float()
    public brokerage: number = 0;

    @Attributes.Float()
    public moneyMarkedRate: number = 0;

    @Attributes.Float()
    public minLumpSumAmount: number = 0;

    @Attributes.Float()
    public annualContributionLimit: number = 0;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew) {
            return "New trade cost";
        } else {
            return "Trade Cost";
        }
    }
}