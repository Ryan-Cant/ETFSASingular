import { Attributes, List, ModelBase, NeoModel, Rules, Utils, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';
import TradeCost, { TradeFees } from './TradeCost';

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

    @Attributes.NoTracking()
    public tradeCosts = new TradeCost();
    
    @Attributes.NoTracking()
    public tradeFees = new TradeFees();

    @Attributes.NoTracking()
    public valueAvailable: number = 0;

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(c => c.amount <= 0, "The withdrawal amount can't be 0 or less. Please enter a higher amount.");
        rules.failWhen(c => c.amount < c.tradeFees.totalFees, "The withdrawal amount is lower than the total fees. Please enter a higher amount.");
        rules.failWhen(c => c.amount > c.valueAvailable, "The withdrawal amount exceeds the amount in this account. Please enter a lower amount.");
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

    public InstrumentsToDetails = new List(InstrumentsToDetails);

    @Attributes.Float()
    public amount: number = 0;

    public otp: string = "";

    // Client only properties / methods

    @Attributes.NoTracking()
    public tradeCosts = new TradeCost();
    
    @Attributes.NoTracking()
    public tradeFees = new TradeFees();

    @Attributes.NoTracking()
    public tradeFeesNow: number = 0;

    @Attributes.NoTracking()
    public valueAvailable: number = 0;

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        Switch.validTradeRules = rules.add(this.validTradeRules);
    }

    private validTradeRules (rule: Validation.IRuleContext) {
        if (this.InstrumentsToDetails.length < 1) {
            rule.addError("Please choose an instrument to switch with.");
        } else {
            if (this.amount <= 0) {
                rule.addError("The amounts entered is too low. Please enter a higher amounts.");
            } else if (this.amount < this.tradeFees.totalFees) {
                rule.addError("The withdrawal amounts is lower than the total fees. Please enter a higher amounts.");
            } else if (this.amount > this.valueAvailable) {
                rule.addError("The total withdrawal amount exceeds the available holdings. Please enter lower amounts.");
            }
        }
    }

    public static validTradeRules: Validation.IRule | null = null;

    public toString(): string {
        if (this.isNew || !this.otp) {
            return "New switch";
        } else {
            return this.otp;
        }
    }
}

@NeoModel
export class InstrumentsToDetails extends ModelBase {

    @Attributes.Integer()
    public instrumentID_To: number = 0;

    @Attributes.Float()
    public amount: number = 0;

    // Client only properties / methods

    @Attributes.NoTracking()
    public percentage: number = 0;

    @Attributes.NoTracking()
    public estimatedUnits: number = 0;
    
    @Attributes.NoTracking()
    public minimumRandValue: number = 0;

    @Attributes.NoTracking()
    public minimumPercentageValue: number = 0;

    @Attributes.NoTracking()
    public minimumEstimatedUnits: number = 1;

    @Attributes.NoTracking()
    public tradeFees = new TradeFees();

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(c => c.amount <= 0, "The amount entered is too low. Please enter a higher amount.");
        rules.failWhen(c => c.estimatedUnits < c.minimumEstimatedUnits, `Estimated units need to be more than ${this.minimumEstimatedUnits}, please increase the amount for this instrument or choose a different instrument.`);
        rules.failWhen(c => c.amount < c.minimumRandValue, "Minimum amount not reached for this instrument. Please enter a higher amount.")
        rules.failWhen(c => c.percentage < c.minimumPercentageValue, "Minimum percentage not reached for this instrument. Please enter a higher percentage.")
        rules.failWhen(c => c.instrumentID_To === 0 || c.instrumentID_To === null, "Please choose an instrument.")
    }
}