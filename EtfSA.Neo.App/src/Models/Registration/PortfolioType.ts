import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class PortfolioType extends ModelBase {

    public portfolioTypeID: number = 0;

    public portfolioTypeName: string = "";

    public taxFree: boolean = false;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.portfolioTypeName) {
            return "New portfolio type";
        } else {
            return this.portfolioTypeName;
        }
    }
}