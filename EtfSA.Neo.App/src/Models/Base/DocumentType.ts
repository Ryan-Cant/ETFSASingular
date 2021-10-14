import { NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';

@NeoModel
export default class DocumentType extends ApiModelBase {

    public documentTypeID: number = 0;

    public documentTypeName: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.documentTypeName) {
            return "New document type";
        } else {
            return this.documentTypeName;
        }
    }
}