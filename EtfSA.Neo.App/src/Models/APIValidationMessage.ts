import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class APIValidationMessage extends ModelBase {

    public validationCategory: string = "";

    public primaryProperty: string = "";

    public detail: string = "";
  
    protected addBusinessRules(rules: Validation.Rules<this>) {
        
    }
}
