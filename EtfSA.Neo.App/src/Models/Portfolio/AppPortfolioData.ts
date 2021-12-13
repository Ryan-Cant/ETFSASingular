import { Attributes, ModelBase, NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../../Services/AppService';
import PortfolioCatalogue from '../Catalogue/PortfolioCatalogue';
import { GraphData } from './GraphData';
import GraphDataCriteria from './GraphDataCriteria';
import { PortfolioBalance } from './PortfolioBalance';
import { IValueByClass } from './ValueByClass';

@NeoModel
export default class AppPortfolioData extends ModelBase {

    constructor(public portfolioId: number,
        private portfolioTypeId: number,
        private porfolioApiClient = AppService.get(Types.ApiClients.PortfolioApiClient),
        private appCache = AppService.get(Types.Services.AppDataCache)) {
        super();
    }

    private _portfolioBalance: PortfolioBalance | null = null;

    private portfolioCatalogue: PortfolioCatalogue | null = null;

    @Attributes.Observable(false)
    private portfolioBalancePromise: Promise<any> | null = null;

    public get portfolioBalance() {
        if (!this._portfolioBalance) {
            this.fetchPortfolio();
        }
        return this._portfolioBalance;
    }

    public async getPortfolioAsync() {
        const balance = this.portfolioBalance;
        if (balance !== null) {
            return Promise.resolve(this._portfolioBalance!);
        } else {
            await this.portfolioBalancePromise;
            return this.portfolioBalance!;
        }
    }

    private async fetchPortfolio() {
        if (!this.portfolioBalancePromise) {
            this.portfolioBalancePromise = this.porfolioApiClient.getPortfolioBalance(this.portfolioTypeId);
            this.initialise();
            const result = await this.portfolioBalancePromise;

            this._portfolioBalance = PortfolioBalance.fromJSObject<PortfolioBalance>(result.data);
            this.portfolioBalancePromise = null;
        }

        return this._portfolioBalance;
    }

    private async initialise() {
        this.portfolioCatalogue = await this.appCache.getPortfolioCatalogue();
        this.fetchGraphData();
    }

    public get assetAllocationByClass(): IValueByClass[] | null {
        const balance = this.portfolioBalance;
        if (balance && this.portfolioCatalogue) {

            const allocations = balance.instruments.groupBy(c => `${c.assetClassId ?? 0} ${c.regionId ?? 0}`, (k, i, d) => {
               
                const assetClass = this.portfolioCatalogue!.assetClasses.find(c => c.assetClassID === i.assetClassId) ?? "";
                const region = this.portfolioCatalogue!.regions.find(c => c.regionID === i.regionId) ?? "";
                
                return { 
                    assetClass: (assetClass && region) ? `${region} ${assetClass}` : "Uncategorised",
                    value: d.sum(c => c.valueTotal) 
                };
            });

            if (balance.cashAvailable > 0) {
                allocations.push({ assetClass: "Cash", value: balance.cashAvailable });
            }

            return allocations.sortBy(c => c.value, "desc");
        }
        return null;
    }

    // Graph data

    public graphCriteria = new GraphDataCriteria();
    public graphData: GraphData | null = null;

    public graphTask = AppService.get(Types.Neo.TaskRunner);

    public async fetchGraphData() {
        const result = await this.graphTask.waitFor(this.porfolioApiClient.getGraphData(this.portfolioTypeId, this.graphCriteria.toQueryObject()));

        this.graphData = GraphData.fromJSObject<GraphData>(result.data);
    }
}