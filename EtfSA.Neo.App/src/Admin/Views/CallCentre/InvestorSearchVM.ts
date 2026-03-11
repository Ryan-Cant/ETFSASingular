import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IInvestorSearchResultDto, ICallCentreApiClient } from '../../ApiClients/CallCentreApiClient';
import SearchCriteriaModel from '../../Models/SearchCriteriaModel';

@NeoModel
export default class InvestorSearchVM extends Views.ViewModelBase {

    public searchCriteria = new SearchCriteriaModel();
    public investors: IInvestorSearchResultDto[] = [];
    public selectedInvestor: IInvestorSearchResultDto | null = null;
    public activeTab: string = 'personal';

    private apiClient: ICallCentreApiClient;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    ) {
        super(taskRunner);
        this.apiClient = AppService.get(AdminTypes.ApiClients.CallCentreApiClient);
    }

    public async search() {
        if (!this.searchCriteria.searchTerm.trim()) {
            this.notifications.addWarning("Search", "Please enter a search term.");
            return;
        }
        await this.taskRunner.run(async () => {
            const response = await this.apiClient.searchInvestors(this.searchCriteria.searchTerm);
            runInAction(() => {
                this.investors = response.data;
                this.selectedInvestor = null;
            });
        });
    }

    public selectInvestor(investor: IInvestorSearchResultDto) {
        if (this.selectedInvestor?.investorId === investor.investorId) {
            this.selectedInvestor = null;
        } else {
            this.selectedInvestor = investor;
            this.activeTab = 'personal';
        }
    }

    public setActiveTab(tab: string) {
        this.activeTab = tab;
    }
}
