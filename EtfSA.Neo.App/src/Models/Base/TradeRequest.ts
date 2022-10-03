import { Attributes, List, Misc, NeoModel, NumberUtils, Rules, Utils, Validation } from '@singularsystems/neo-core';
import { observable } from 'mobx';
import APIModelBase from '../Library/APIModelBase';
import { ContributionType } from '../Registration/Enums/ContributionType';
import { DebitOrderDates } from '../Registration/Enums/DebitOrderDate';
import { PaymentType } from '../Registration/Enums/PaymentType';
import { InstrumentsToDetails } from "./InstrumentsToDetails";
import TradeCost, { TradeFees } from './TradeCost';


abstract class TradeRequestBase extends APIModelBase {

    public portfolioTypeID: number = 0;

    public otp: string = "";

    @Attributes.Float()
    public amount: number = 0;

    // Client only properties / methods
    @Attributes.NoTracking()
    public tradeCosts = new TradeCost();

    @Attributes.NoTracking()
    public tradeFees = new TradeFees();

    @Attributes.NoTracking()
    public valueAvailable: number = 0;

    @Attributes.NoTracking()
    public instrumentName: string = "";

    @Attributes.NoTracking()
    public hasTradeCosts: boolean = true;

    abstract validTradeRules(rule: Validation.IRuleContext): void

    static validTradeRules: Validation.IRule | null = null;

    abstract toString(): string

    abstract calcTradeFees(): void
}

@NeoModel
export class TradeRequest extends APIModelBase {

    public guid: string = Utils.emptyGuid();

    public portfolioID: number = 0;

    public portfolioTypeID: number = 0;

    @Rules.Required()
    public instrumentID: number = 0;

    public tradeTypeID: number = 0;

    public paymentMothodID: number = 0;

    @Rules.Required()
    @Attributes.Date()
    public requestDateTime: Date | null = null;
    @Rules.Required()
    @Attributes.Float()
    public amount: number = 0;

    @Attributes.Float()
    public noOfUnits: number = 0;

    // Client only properties / methods

    public toString(): string {
        if (this.isNew || !this.guid) {
            return "New trade request";
        } else {
            return this.guid;
        }
    }
}

@NeoModel
export class Purchase extends TradeRequestBase {
    public contributionType: ContributionType = ContributionType.OnceOffInvestment

    public paymentType: PaymentType = PaymentType.OnceoffCollection

    public debitOrderDate: DebitOrderDates = DebitOrderDates.three

    public selectedInstruments = new List(InstrumentsToDetails)

    // Client only properties / methods
    public get totalPurchaseAmount() {
        let amount = this.selectedInstruments.sum((instrument) => instrument.amount)

        return amount + this.tradeFees.totalFees
    }

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        Purchase.validTradeRules = rules.add(this.validTradeRules);
    }

    calcTradeFees() {
        this.tradeFees = this.selectedInstruments.length > 0 
            ? this.tradeCosts.getFees(this.totalPurchaseAmount)
            : new TradeFees()
    }

    validTradeRules(rule: Validation.IRuleContext): void {
        if (this.selectedInstruments.length < 1) {
            rule.addError("Please select an instrument to purchase.");
        } else {
            if (this.amount <= 0) {
                rule.addError("The amounts entered are too low. Please enter higher amounts.");
            } else if (this.amount < this.tradeFees.totalFees) {
                rule.addError("The withdrawal amounts are lower than the total fees. Please enter higher amounts.");
            } else if (this.amount > this.valueAvailable) {
                rule.addError("The total withdrawal amount exceeds the available holdings. Please enter lower amounts.");
            }
        }
    }

    toString(): string {
        throw new Error('Method not implemented.');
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

    public instrumentsToDetails = new List(InstrumentsToDetails);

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

    @Attributes.NoTracking()
    public instrumentName: string = "";

    @Attributes.NoTracking()
    public hasTradeCosts: boolean = true;

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        Switch.validTradeRules = rules.add(this.validTradeRules);
    }

    private validTradeRules(rule: Validation.IRuleContext) {
        if (this.instrumentsToDetails.length < 1) {
            rule.addError("Please choose an instrument to switch with.");
        } else {
            if (this.amount <= 0) {
                rule.addError("The amounts entered are too low. Please enter higher amounts.");
            } else if (this.amount < this.tradeFees.totalFees) {
                rule.addError("The withdrawal amounts are lower than the total fees. Please enter higher amounts.");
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

    public setTradeFees() {
        var totalInstrumentToTradeFees = new TradeFees();

        // Calculate fees for each instrument to
        this.instrumentsToDetails.forEach(e => {
            totalInstrumentToTradeFees.brokerage = totalInstrumentToTradeFees.brokerage + e.tradeFees.brokerage;
            totalInstrumentToTradeFees.vat = totalInstrumentToTradeFees.vat + e.tradeFees.vat;
            totalInstrumentToTradeFees.strateFee = totalInstrumentToTradeFees.strateFee + e.tradeFees.strateFee;
        });

        // Calculate fees for the instrument from
        this.tradeFees = this.hasTradeCosts ? this.tradeCosts.getFees(this.amount) : new TradeFees();
        this.tradeFees.brokerage = this.tradeFees.brokerage + totalInstrumentToTradeFees.brokerage;
        this.tradeFees.vat = this.tradeFees.vat + totalInstrumentToTradeFees.vat;
        this.tradeFees.strateFee = this.tradeFees.strateFee + totalInstrumentToTradeFees.strateFee;
    }

}