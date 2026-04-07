import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import AdminDashboardVM from './AdminDashboardVM';

class AdminDashboardViewParams { }

@observer
export default class AdminDashboardView extends Views.ViewBase<AdminDashboardVM, AdminDashboardViewParams> {

    public static params = new AdminDashboardViewParams();

    constructor(props: unknown) {
        super("Admin Dashboard", AdminDashboardVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const stats = this.viewModel.stats;

        return (
            <div className="admin-dashboard">
                <Neo.Card title="Dashboard" icon="fa-tachometer-alt">
                    {!stats &&
                        <p className="text-muted">Loading dashboard data...</p>}

                    {stats &&
                        <Neo.GridLayout md={3} xl={6} withGaps>
                            <Neo.Card title="Pending Documents" className="dashboard-stat-card text-center">
                                <h3>{stats.pendingDocuments}</h3>
                            </Neo.Card>
                            <Neo.Card title="Pending Banking Auth" className="dashboard-stat-card text-center">
                                <h3>{stats.pendingBankingAuth}</h3>
                            </Neo.Card>
                            <Neo.Card title="Pending Changes" className="dashboard-stat-card text-center">
                                <h3>{stats.pendingChanges}</h3>
                            </Neo.Card>
                            <Neo.Card title="Total Investors" className="dashboard-stat-card text-center">
                                <h3>{stats.totalInvestors}</h3>
                            </Neo.Card>
                            <Neo.Card title="Active Investors" className="dashboard-stat-card text-center">
                                <h3>{stats.activeInvestors}</h3>
                            </Neo.Card>
                            <Neo.Card title="Recent Registrations" className="dashboard-stat-card text-center">
                                <h3>{stats.recentRegistrations}</h3>
                            </Neo.Card>
                        </Neo.GridLayout>}
                </Neo.Card>
            </div>
        );
    }
}
