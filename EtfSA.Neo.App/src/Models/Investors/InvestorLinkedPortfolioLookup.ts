import { LookupBase, NeoModel } from '@singularsystems/neo-core';

@NeoModel
export default class InvestorLinkedPortfolioLookup extends LookupBase {

    public portfolioID: number = 0;

    public portfolioTypeID: number = 0;

    public portfolioType: string = "";

    public isTaxFree: boolean = false;

    public isPrimary: boolean = false;

    // Client only properties / methods
}