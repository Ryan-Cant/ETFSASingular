import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class APIValidationMessage extends ModelBase {

    public ValidationCategory: string = "";

    public PrimaryProperty: string = "";

    public Detail: string = "";
  
    protected addBusinessRules(rules: Validation.Rules<this>) {
        
    }
}
