import { ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class ChangePassword extends ModelBase {

    public oldPassword: string = "";

    public newPassword: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.oldPassword) {
            return "New change password";
        } else {
            return this.oldPassword;
        }
    }
}