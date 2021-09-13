import { ModelBase, NeoModel, Rules, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class RegistrationToken extends ModelBase {

    public regToken: string = "";
  
    protected addBusinessRules(rules: Validation.Rules<this>) {
        
    }
}
