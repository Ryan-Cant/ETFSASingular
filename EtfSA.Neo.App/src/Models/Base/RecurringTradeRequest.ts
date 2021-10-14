import { Attributes, ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';

@NeoModel
export class RecurringTradeRequest extends ModelBase {

    public recurringTradeRequestID: number = 0;

    public portfolioID: number = 0;

    public portfolioTypeID: number = 0;

    @Attributes.Integer()
    public debitOrderDay: number = 0;

    public instrumentID: number = 0;

    @Attributes.Float()
    public amount: number = 0;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew) {
            return "New recurring trade request";
        } else {
            return "Recurring Trade Request";
        }
    }
}

@NeoModel
export class RecurringTradeRequestPost extends ModelBase {

    public portfolioTypeID: number = 0;

    @Attributes.Integer()
    public debitOrderDay: number = 0;

    public instrumentID: number = 0;

    @Attributes.Float()
    public amount: number = 0;

    public otp: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.otp) {
            return "New recurring trade request post";
        } else {
            return this.otp;
        }
    }
}

@NeoModel
export class RecurringTradeRequestCancel extends ModelBase {

    public portfolioTypeID: number = 0;

    public instrumentID: number = 0;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew) {
            return "New recurring trade request cancel";
        } else {
            return "Recurring Trade Request Cancel";
        }
    }
}

@NeoModel
export class DebitOrderDays extends ModelBase {

    @Attributes.Integer()
    public dayOfMonth: number = 0;

    public description: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.description) {
            return "New debit order days";
        } else {
            return this.description;
        }
    }
}