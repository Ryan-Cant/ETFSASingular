import { ModelBase, NeoModel, Rules, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class LoginResult extends ModelBase {

    public authToken: string = "";
    public expiryDate: Date = new Date();
  
    protected addBusinessRules(rules: Validation.Rules<this>) {
        
    }
}
