import { Attributes, ModelBase, NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../../Services/AppService';
import { PortfolioBalance } from './PortfolioBalance';

@NeoModel
export default class AppPortfolioData extends ModelBase {

    constructor(public portfolioId: number,
        private portfolioTypeId: number,
        private porfolioApiClient = AppService.get(Types.ApiClients.PortfolioApiClient)) {
        super();
    }

    private _portfolioBalance: PortfolioBalance | null = null;

    @Attributes.Observable(false)
    private portfolioBalancePromise: Promise<any> | null = null;

    public get portfolioBalance() {
        if (!this._portfolioBalance) {
            this.fetchPortfolio();
        }
        return this._portfolioBalance;
    }

    public async getPortfolioAsync() {
        const investor = this.portfolioBalance;
        if (investor !== null) {
            return Promise.resolve(this._portfolioBalance!);
        } else {
            await this.portfolioBalancePromise;
            return this.portfolioBalance!;
        }
    }

    private async fetchPortfolio() {
        if (!this.portfolioBalancePromise) {
            this.portfolioBalancePromise = this.porfolioApiClient.getPortfolioBalance(this.portfolioTypeId);
            const result = await this.portfolioBalancePromise;

            this._portfolioBalance = PortfolioBalance.fromJSObject<PortfolioBalance>(result.data);
            this.portfolioBalancePromise = null;
        }

        return this._portfolioBalance;
    }
}