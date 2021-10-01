import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';


@NeoModel
export default class InvestorStatus extends ModelBase {

    public investorStatusID: number = 0;

    public status: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.status) {
            return "New investor status";
        } else {
            return this.status;
        }
    }
}