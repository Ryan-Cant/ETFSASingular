import { Attributes, List, Misc, ModelBase, NeoModel, NumberUtils, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';
import { InvestmentType } from '../Registration/Enums/InvestmentType';
import { PaymentType } from '../Registration/Enums/PaymentType';
import TradeCost, { TradeFees } from './TradeCost';
import { InstrumentDetail } from '../instrument/InstrumentDetail';
import { RecurringTradeRequestPost } from './RecurringTradeRequest';

@NeoModel
export class TradeRequest extends ModelBase {

    constructor(public tradeType: typeof Purchase | typeof Switch) {
        super();
    }

    public portfolioTypeID: number = 0;
    
    @Attributes.OnChanged<TradeRequest>(t => t.investmentTypeChange, false)
    public investmentTypeID: InvestmentType = InvestmentType.OnceOffInvestment;

    public paymentMethodID: PaymentType = PaymentType.EFT;

    public debitOrderDay: number = 0;

    public otp: string = "";

    @Attributes.Integer()
    public fromInstrumentID: number = 0;

    public selectedInstruments = new List(InstrumentDetail);

    public get totalPurchaseAmount() {
        return this.selectedInstruments.sum(c => c.amount);
    }

    public get totalPercentage() {
        return this.selectedInstruments.sum(c => c.percentage);
    }

    public get estimatedFinalAmount() {
        return this.totalPurchaseAmount - this.tradeFees.totalFees;
    }

    public static validTradeRules: Validation.IRule | null = null;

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
    public hasAcceptedTermsAndConditions: boolean = false;

    @Attributes.NoTracking()
    public hasAcceptedDebitOrderAuthority: boolean = false;

    @Attributes.NoTracking()
    public maximumInstrumentTradeValue: number = 150000;
    
    private investmentTypeChange() {
        if (this.investmentTypeID === InvestmentType.RecurringInvestment) {
            this.paymentMethodID = PaymentType.OnceOffCollection;
        }
    }

    public amountExceedsAvailable() {
        if (this.valueAvailable < (this.selectedInstruments.sum(c => c.amount) || this.selectedInstruments.sum(c => c.percentage))) {
            return true;
        }

        return false;
    }

    public toPurchase(): Purchase {
        return Purchase.mapFrom(this);
    }

    public toSwitch(): Purchase {
        return Switch.mapFrom(this);
    }

    public toRecurringTradeRequest(): RecurringTradeRequestPost {
        let recurringTradeRequest = new RecurringTradeRequestPost();

        recurringTradeRequest.portfolioTypeID = this.portfolioTypeID;
        recurringTradeRequest.debitOrderDay = this.debitOrderDay;
        recurringTradeRequest.otp = this.otp;

        this.selectedInstruments.forEach(c => recurringTradeRequest.selectedInstruments.push({ instrumentID: c.instrument, amount: c.amount } as InstrumentDetail));

        return recurringTradeRequest;
    }

    public ensureAtLeastOneInstrument() {
        if (this.selectedInstruments.length === 0) {
            this.selectedInstruments.addNew();
            this.calculateFees();
        }
    }

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        TradeRequest.validTradeRules = rules.add(this.validTradeRules);
    }

    validTradeRules(rule: Validation.IRuleContext): void {

        if (this.tradeType === Switch) {
            if (this.fromInstrumentID == 0) {
                rule.addError("Please choose an instrument to switch from");
            }

            if (this.selectedInstruments.sum(c => c.amount) > this.valueAvailable) {
                rule.addError("The total withdrawal amount exceeds the available holdings. Please enter lower amounts");
            }
        } else {
            if (this.investmentTypeID === InvestmentType.RecurringInvestment && this.debitOrderDay === 0) {
                rule.addError("Please select debit order day");
            }

            if (this.paymentMethodID === PaymentType.OnceOffCollection && this.selectedInstruments.some(c => c.amount > this.maximumInstrumentTradeValue)) {
                rule.addError(`Please ensure the amount for each instrument has a maximum of ${NumberUtils.format(150000, Misc.NumberFormat.CurrencyDecimals)}`);
            }
        }
    }

    calculateFees() {
        let tradeFees = new TradeFees();

        this.selectedInstruments.forEach(e => {
            if (e.instrumentID !== null) {
                let fees = this.tradeCosts.getFees(e.amount);

                tradeFees.brokerage += fees.brokerage;
                tradeFees.vat += fees.vat;
                tradeFees.strateFee += fees.strateFee;
            }
        });

        this.tradeFees = tradeFees;
    }
}

@NeoModel
export class Purchase extends APIModelBase {

    public portfolioTypeID: number = 0;

    public paymentMethodID: PaymentType = PaymentType.EFT;

    public otp: string = "";

    public selectedInstruments = new List(InstrumentDetail);

    // Client only properties / methods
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

    public selectedInstruments = new List(InstrumentDetail);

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
        if (this.selectedInstruments.length < 1) {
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

    // public setTradeFees() {
    //     var totalInstrumentToTradeFees = new TradeFees();

    //     // Calculate fees for each instrument to
    //     this.selectedInstruments.forEach(e => {
    //         totalInstrumentToTradeFees.brokerage = totalInstrumentToTradeFees.brokerage + e.tradeFees.brokerage;
    //         totalInstrumentToTradeFees.vat = totalInstrumentToTradeFees.vat + e.tradeFees.vat;
    //         totalInstrumentToTradeFees.strateFee = totalInstrumentToTradeFees.strateFee + e.tradeFees.strateFee;
    //     });

    //     // Calculate fees for the instrument from
    //     this.tradeFees = this.hasTradeCosts ? this.tradeCosts.getFees(this.amount) : new TradeFees();
    //     this.tradeFees.brokerage = this.tradeFees.brokerage + totalInstrumentToTradeFees.brokerage;
    //     this.tradeFees.vat = this.tradeFees.vat + totalInstrumentToTradeFees.vat;
    //     this.tradeFees.strateFee = this.tradeFees.strateFee + totalInstrumentToTradeFees.strateFee;
    // }
}