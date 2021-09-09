import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class LoginParameter extends ModelBase {

    public authToken: string = "";

    public expiryDate: Date = new Date();

    public userID: number = 0;

    public userName: string = "";
    
    public fullName: string = "test";
  
    protected addBusinessRules(rules: Validation.Rules<this>) {
        
    }
}
