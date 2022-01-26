import { Attributes, List, LookupBase, NeoModel } from '@singularsystems/neo-core';
import { RecurringTradeRequest } from '../Base/RecurringTradeRequest';

@NeoModel
export default class InvestorLinkedPortfolioLookup extends LookupBase {

    public portfolioID: number = 0;

    public portfolioTypeID: number = 0;

    public portfolioType: string = "";

    public isPrimary: boolean = false;

    public reinvestDividends: boolean = false;

    @Attributes.Observable()
    @Attributes.Integer()
    public debitOrderDay: number | null = null;

    @Attributes.Observable()
    @Attributes.Nullable()
    @Attributes.Float()
    public debitOrderAmount: number | null = null;

    // Client only properties / methods

    @Attributes.Observable()
    public pendingReinvestDividends: boolean = false;

    protected onDeserialiseCompleted(wasCreated: boolean): void {
        this.pendingReinvestDividends = this.reinvestDividends;
    }

    public get totalDebitOrderAmount() {
        return this.debitOrderList.sum(c => c.amount);
    }

    // This is populated when managing debit orders.
    public hasFetchedDebitOrders = false;
    public debitOrderList = new List(RecurringTradeRequest);
}