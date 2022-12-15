import { Attributes, List, Misc, NeoModel, Validation } from '@singularsystems/neo-core';
import APIModelBase from '../Library/APIModelBase';
import { InvestmentType } from '../Registration/Enums/InvestmentType';
import { PaymentType } from "../Registration/Enums/PaymentType";

@NeoModel
export class Cart extends APIModelBase {

    public cartID: number = 0;

    public portfolioID: number = 0;

    public sourceOfFundsID: number = 0;

    public sourceOfFundsDescription: string = "";

    @Attributes.Integer()
    public investmentType: InvestmentType = InvestmentType.OnceOffInvestment;

    public paymentMethodID: PaymentType = PaymentType.EFT;

    @Attributes.Integer()
    @Attributes.Nullable()
    public debitOrderDay: number | null = 0;

    public sourceOfFundsDescriptionRequired: boolean = false;

    @Attributes.Date(Misc.TimeZoneFormat.None)
    public modifiedDate: Date = new Date();

    public cartDetails = new List(CartDetail);

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew || !this.sourceOfFundsDescription) {
            return "New cart";
        } else {
            return this.sourceOfFundsDescription;
        }
    }
}

@NeoModel
export class CartDetail extends APIModelBase {

    public cartDetailID: number = 0;

    public cartID: number = 0;

    public instrumentID: number = 0;

    @Attributes.Float()
    public amount: number = 0;

    // public trackingState: TrackingState | null = null;

    // Client only properties / methods

    protected addBusinessRules(rules: Validation.Rules<this>) {
        super.addBusinessRules(rules);
    }

    public toString(): string {
        if (this.isNew) {
            return "New investor cart details";
        } else {
            return "Investor Cart Details";
        }
    }
}