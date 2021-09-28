import { List, ModelBase, NeoModel, Utils, Validation } from '@singularsystems/neo-core';
import APIValidationMessage from './APIValidationMessage';

@NeoModel
export default class APIResponse extends ModelBase {
    public success: boolean = false;

    public guid: string = Utils.emptyGuid();
    public objectType: string = "";

    public apiValidationMessageList: Array<APIValidationMessage> | null = new List(APIValidationMessage);
    
    public additionalData: string = "";
    
    protected addBusinessRules(rules: Validation.Rules<this>) {
    }
}