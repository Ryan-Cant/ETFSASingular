import { List, ModelBase, NeoModel, Utils, Validation } from '@singularsystems/neo-core';
import APIValidationMessage from './APIValidationMessage';

@NeoModel
export default class APIResponse extends ModelBase {
    public Success: boolean = false;

    public GUID: string = Utils.emptyGuid();
    public ObjectType: string = "";

    public APIValidationMessageList: Array<APIValidationMessage> | null = new List(APIValidationMessage);
    
    
    protected addBusinessRules(rules: Validation.Rules<this>) {
    }
}