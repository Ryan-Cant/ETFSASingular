import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import AdminDashboardVM from './AdminDashboardVM';

class AdminDashboardViewParams {}

@observer
export default class AdminDashboardView extends Views.ViewBase<AdminDashboardVM, AdminDashboardViewParams> {

    public static params = new AdminDashboardViewParams();

    constructor(props: unknown) {
        super("Admin Dashboard", AdminDashboardVM, props);
    }

    protected viewParamsUpdated() {}

    public render() {
        const stats = this.viewModel.stats;

        return (
            <div className="admin-dashboard py-4">

                <h2 className="mb-4">Admin Dashboard</h2>

                {!stats && (
                    <div className="text-center py-5">
                        <div className="spinner-border text-primary mb-3" />
                        <p className="text-muted mb-0">Loading dashboard data...</p>
                    </div>
                )}

                {stats && (
                    <Neo.GridLayout md={2} lg={3} xl={6} withGaps>

                        <Neo.Card className="dashboard-stat-card text-center p-4">
                            <i className="fa fa-file-alt fa-2x text-primary mb-2" />
                            <h3>{stats.pendingDocuments}</h3>
                            <p className="text-muted mb-0">Pending Documents</p>
                        </Neo.Card>

                        <Neo.Card className="dashboard-stat-card text-center p-4">
                            <i className="fa fa-university fa-2x text-warning mb-2" />
                            <h3>{stats.pendingBankingAuth}</h3>
                            <p className="text-muted mb-0">Pending Banking Auth</p>
                        </Neo.Card>

                        <Neo.Card className="dashboard-stat-card text-center p-4">
                            <i className="fa fa-exchange-alt fa-2x text-info mb-2" />
                            <h3>{stats.pendingChanges}</h3>
                            <p className="text-muted mb-0">Pending Changes</p>
                        </Neo.Card>

                        <Neo.Card className="dashboard-stat-card text-center p-4">
                            <i className="fa fa-users fa-2x text-dark mb-2" />
                            <h3>{stats.totalInvestors}</h3>
                            <p className="text-muted mb-0">Total Investors</p>
                        </Neo.Card>

                        <Neo.Card className="dashboard-stat-card text-center p-4">
                            <i className="fa fa-user-check fa-2x text-success mb-2" />
                            <h3>{stats.activeInvestors}</h3>
                            <p className="text-muted mb-0">Active Investors</p>
                        </Neo.Card>

                        <Neo.Card className="dashboard-stat-card text-center p-4">
                            <i className="fa fa-user-plus fa-2x text-secondary mb-2" />
                            <h3>{stats.recentRegistrations}</h3>
                            <p className="text-muted mb-0">Recent Registrations</p>
                        </Neo.Card>

                    </Neo.GridLayout>
                )}
            </div>
        );
    }
}