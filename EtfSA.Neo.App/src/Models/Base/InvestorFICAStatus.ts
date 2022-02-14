import { NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';

@NeoModel
export default class InvestorFicaStatus extends ApiModelBase {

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