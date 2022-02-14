import { Attributes, NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';

@NeoModel
export default class MaintenanceDocument extends ApiModelBase {

    public maintenanceDocumentID: number = 0;

    @Attributes.Nullable()
    public documentID: number | null = null;

    @Attributes.Nullable()
    public maintenanceDocTypeID: number | null = null;

    public documentName: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.documentName) {
            return "New maintenance document";
        } else {
            return this.documentName;
        }
    }
}