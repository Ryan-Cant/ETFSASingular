import { ModelBase, NeoModel, Rules, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class LoginDetail extends ModelBase {

    public loginDetailId: number = 0;

    @Rules.Required()
    public userName: string = "";

    @Rules.Required()
    public password: string = "";
  
    protected addBusinessRules(rules: Validation.Rules<this>) {
        
    }
}
