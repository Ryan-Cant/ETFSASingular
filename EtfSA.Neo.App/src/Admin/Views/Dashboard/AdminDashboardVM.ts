import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { IDashboardStatsDto } from '../../ApiClients/DashboardApiClient';

@NeoModel
export default class AdminDashboardVM extends Views.ViewModelBase {

    public stats: IDashboardStatsDto | null = null;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private dashboardApiClient = AppService.get(AdminTypes.ApiClients.DashboardApiClient),
    ) {
        super(taskRunner);
    }

    public async initialise() {
        await this.taskRunner.run(async () => {
            const response = await this.dashboardApiClient.getDashboardStats();
            this.stats = response.data;
        });
    }
}
