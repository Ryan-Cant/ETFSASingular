import { Attributes, NeoModel, Rules, Utils, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';

export class TradeRequests {

    // Client only properties / methods
}

@NeoModel
export class TradeRequest extends APIModelBase {

    public guid: string = Utils.emptyGuid();

    public portfolioID: number = 0;

    public portfolioTypeID: number = 0;

    public instrumentID: number = 0;

    public tradeTypeID: number = 0;

    public paymentMothodID: number = 0;

    @Rules.Required()
    @Attributes.Date()
    public requestDateTime: Date | null = null;

    @Attributes.Float()
    public amount: number = 0;

    @Attributes.Float()
    public noOfUnits: number = 0;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.guid) {
            return "New trade request";
        } else {
            return this.guid;
        }
    }
}

@NeoModel
export class Purchase extends APIModelBase {

    public portfolioTypeID: number = 0;

    public instrumentID: number = 0;

    public paymentMethodID: number = 0;

    @Attributes.Float()
    public amount: number = 0;

    public otp: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.otp) {
            return "New purchase";
        } else {
            return this.otp;
        }
    }
}

@NeoModel
export class Sale extends APIModelBase {

    public portfolioTypeID: number = 0;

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
            return "New sale";
        } else {
            return this.otp;
        }
    }
}

@NeoModel
export class Switch extends APIModelBase {

    public portfolioTypeID: number = 0;

    @Attributes.Integer()
    public instrumentID_From: number = 0;

    @Attributes.Integer()
    public instrumentID_To: number = 0;

    @Attributes.Float()
    public amount: number = 0;

    public otp: string = "";

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.otp) {
            return "New switch";
        } else {
            return this.otp;
        }
    }
}