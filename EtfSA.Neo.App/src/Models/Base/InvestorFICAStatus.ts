import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class InvestorFicaStatus extends ModelBase {

    public investorFICAStatusID: number = 0;

    public investorFICAStatus: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.investorFICAStatus) {
            return "New investor fica status";
        } else {
            return this.investorFICAStatus;
        }
    }
}