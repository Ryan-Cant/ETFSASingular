import { Attributes, NeoModel, Rules, Validation, ValueObject } from '@singularsystems/neo-core';
import { IDType } from '../Registration/Enums/IDType';

@NeoModel
export default class UpdateIdentityCommand extends ValueObject {

    public investorId: number = 0;

    @Rules.Required("Identity required")
    public idNo: string = "";

    @Rules.Required()
    public idType: IDType | null = null;

    @Rules.Required()
    public documentId: number | null = null;

    @Attributes.Nullable()
    public additionalDocumentId: number | null = null;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(c => c.idType === IDType.IDCard && c.additionalDocumentId === null, "Back side of Id card must be provided.").onModel();
    }

    public toString(): string {
        return "Update Identity Command";
    }
}