import { NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';

@NeoModel
export default class MaintenanceDocType extends ApiModelBase {

    public maintenanceDocTypeID: number = 0;

    public maintenanceID: object | null = null;

    public maintenanceDocumentType: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.maintenanceDocumentType) {
            return "New maintenance doc type";
        } else {
            return this.maintenanceDocumentType;
        }
    }
}