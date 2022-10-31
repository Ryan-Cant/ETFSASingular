import { Attributes, ModelBase, NeoModel, Validation } from "@singularsystems/neo-core";
import { InvestableType } from "./Enums/InvestableType";
import Instrument from "../instrument/Instrument";
import { TradeFees } from "./TradeCost";
import { Switch } from "./TradeRequest";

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

    @Attributes.NoTracking()
    public instrumentMinimumTradeValue: number = 0;

    @Attributes.NoTracking()
    public modelPortfolioMinimumTradeValue: number = 0;

    @Attributes.NoTracking()
    public minimumTradeValue: number = 0;

    @Attributes.NoTracking()
    public minimumTradePercentage: number = 0;

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);

        rules.failWhen(c => c.estimatedUnits < c.minimumEstimatedUnits, `Estimated units need to be more than ${this.minimumEstimatedUnits}, please increase the amount for this instrument or choose a different instrument.`);
        rules.failWhen(c => c.amount < c.minimumRandValue, "Minimum amount has not been reached for this instrument. Please enter a higher amount.")
        rules.failWhen(c => c.amount < c.minimumTradeValue, c => `Make sure the entered amount has reached R${c.instrumentMinimumTradeValue} for ETFs and R${c.modelPortfolioMinimumTradeValue} for Model Portfolios.`)
        rules.failWhen(c => c.percentage < c.minimumPercentageValue, "Minimum amount has not been reached for this instrument. Please enter a higher percentage.")
        rules.failWhen(c => c.percentage < c.minimumTradePercentage, c => `Make sure the entered percentage equates to a trade amount of at least R${c.instrumentMinimumTradeValue} for ETFs and R${c.modelPortfolioMinimumTradeValue} for Model Portfolios.`)
        rules.failWhen(c => c.instrumentID_To === 0 || c.instrumentID_To === null, "Please choose an instrument.")
    }

    public recalculateSwitchInfo(currentSwitch: Switch, currentInstrument: Instrument) {
        if (currentInstrument.instrumentID !== 0) {
            this.amount = Math.round(this.amount * 100) / 100;

            var sellAmountFees = currentSwitch.tradeCosts.getFees(currentSwitch.amount).totalFees;
            var sellAmountMinusFees = currentSwitch.amount - sellAmountFees;

            // Set minimum values for validations
            this.instrumentMinimumTradeValue = currentSwitch.tradeCosts.instrumentMinimumTradeValue;
            this.modelPortfolioMinimumTradeValue = currentSwitch.tradeCosts.modelPortfolioMinimumTradeValue;

            if (currentInstrument.investableTypeID === InvestableType.Instrument) {
                this.minimumRandValue = currentSwitch.tradeCosts.instrumentMinimumTradeValue;
            } else {
                this.minimumRandValue = currentSwitch.tradeCosts.modelPortfolioMinimumTradeValue;
                // Model portfolios won't have a buy price, thus the estimated units shouldn't be validated
                this.minimumEstimatedUnits = 0;
            }
            this.minimumTradeValue = this.minimumRandValue;
            this.minimumTradePercentage = this.minimumTradeValue / currentSwitch.valueAvailable;
            this.minimumRandValue = this.minimumRandValue > currentInstrument.buyPrice ? this.minimumRandValue : currentInstrument.buyPrice;
            this.minimumPercentageValue = this.minimumRandValue / currentSwitch.valueAvailable;

            // Set estimated units and trade fees
            if (this.amount > 0) {
                this.tradeFees = currentInstrument.hasTradeCosts ? currentSwitch.tradeCosts.getFees(this.amount) : new TradeFees();
                var estimatedUnitsCalculation = ((sellAmountMinusFees * this.amount / currentSwitch.amount) - this.tradeFees.totalFees) / currentInstrument.buyPrice;
                this.estimatedUnits = currentInstrument.buyPrice > 0 ? Math.floor(estimatedUnitsCalculation) : 0;
                currentSwitch.setTradeFees()
            }
        }
    }
}