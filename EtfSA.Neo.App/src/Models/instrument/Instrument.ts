import { Attributes, ModelBase, NeoModel, Validation } from '@singularsystems/neo-core';
import ApiModelBase from '../ApiModelBase';
import { InvestableType } from '../Base/Enums/InvestableType';
import { TradeFees } from '../Base/TradeCost';
import { TradeRequest } from '../Base/TradeRequest';

@NeoModel
export default class Instrument extends ApiModelBase {

    public instrumentID: number = 0;

    public instrumentCode: string = "";

    public instrumentName: string = "";

    @Attributes.Float()
    public buyPrice: number = 0;

    @Attributes.Float()
    public sellPrice: number = 0;

    public moneyMarketInd: boolean = false;

    public oldInd: boolean = false;

    public instrumentDescription: string = "";

    public instrumentRiskRatingID: number = 0;

    public cashInd: boolean = false;

    public hasTradeCosts: boolean = false;

    public smallImageID: number = 0;

    public largeImageID: number = 0;

    @Attributes.Float()
    public totalExpenseRatio: number = 0;

    public isin: string = "";

    @Attributes.Integer()
    public incomeTreatment: number = 0;

    public instrumentProviderID: number = 0;

    public assetClassID: number = 0;

    public strategyID: number = 0;

    public regionID: number = 0;

    public incomeTreatmentDescription: string = "";

    public investableTypeID: number = 0;

    public investableType: string = "";

    public instrumentProviderImageID: number = 0;

    // Client only properties / methods
    @Attributes.NoTracking()
    public isExpanded: boolean = false;

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.instrumentCode) {
            return "New instrument";
        } else {
            return this.instrumentCode;
        }
    }
}

 @NeoModel
 export class SelectedInstrument extends ModelBase {
    public instrumentID: number | null = null;

    @Attributes.NoTracking()
    public instrument: string | null = null;
    
    @Attributes.Float()
    public amount: number = 0;

    @Attributes.NoTracking()
    public estimatedUnits: number = 0;
    
    @Attributes.NoTracking()
    public minimumRandValue: number = 0;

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

        rules.failWhen(c => c.amount < c.minimumRandValue, "Minimum amount has not been reached for this instrument. Please enter a higher amount.")
        rules.failWhen(c => c.estimatedUnits < c.minimumEstimatedUnits, `Estimated units need to be more than ${this.minimumEstimatedUnits}, please increase the amount for this instrument or choose a different instrument.`).onProperties(c => c.amount);
        rules.failWhen(c => c.amount < c.minimumTradeValue, c => `Make sure the entered amount has reached R${c.instrumentMinimumTradeValue} for ETFs and R${c.modelPortfolioMinimumTradeValue} for Model Portfolios.`);
        rules.failWhen(c => c.instrumentID === null, "Please choose an instrument.");
    }

    public setTradeValues(tradeRequest: TradeRequest, instrument: Instrument) {
 
        // Set minimum values for validations
        this.instrumentMinimumTradeValue = tradeRequest.tradeCosts.instrumentMinimumTradeValue;
        this.modelPortfolioMinimumTradeValue = tradeRequest.tradeCosts.modelPortfolioMinimumTradeValue;

        this.minimumRandValue = instrument.investableTypeID === InvestableType.Instrument 
            ? tradeRequest.tradeCosts.instrumentMinimumTradeValue 
            : tradeRequest.tradeCosts.modelPortfolioMinimumTradeValue;
        this.minimumTradeValue = this.minimumRandValue;
        this.minimumTradePercentage = this.minimumTradeValue / tradeRequest.valueAvailable;
        
        if (instrument.investableTypeID === InvestableType.Instrument) {
            this.minimumRandValue = tradeRequest.tradeCosts.instrumentMinimumTradeValue;
        } else {
            this.minimumRandValue = tradeRequest.tradeCosts.modelPortfolioMinimumTradeValue;
            // Model portfolios won't have a buy price, thus the estimated units shouldn't be validated
            this.minimumEstimatedUnits = 0;
        }
        
        // Set estimated units and trade fees
        if (this.amount > 0) {
            this.minimumRandValue = this.minimumRandValue > instrument.buyPrice ? this.minimumRandValue : instrument.buyPrice;
            this.tradeFees = instrument.hasTradeCosts ? tradeRequest.tradeCosts.getFees(this.amount) : new TradeFees();

            if (instrument.investableTypeID === InvestableType.Instrument) {
                var estimatedUnitsCalculation = (this.amount - this.tradeFees.totalFees) / instrument.buyPrice;
                this.estimatedUnits = instrument.buyPrice > 0 ? Math.floor(estimatedUnitsCalculation) : 0;
            } else {
                this.estimatedUnits = 0;
            }
            
            tradeRequest.calculateFees();
        }
    }
}