import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class InvestorType extends ModelBase {

    public investorTypeID: number = 0;

    public investorTypeName: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

}