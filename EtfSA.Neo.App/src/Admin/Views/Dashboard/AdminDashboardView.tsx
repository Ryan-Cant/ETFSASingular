import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import AdminDashboardVM from './AdminDashboardVM';
import Highcharts from 'highcharts';
import HighchartsReact from 'highcharts-react-official';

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
                    <>
                        {/* Stat Cards */}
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

                        {/* Charts */}
                        <Neo.GridLayout md={1} lg={2} withGaps className="mt-4">
                            <Neo.Card className="dashboard-chart-card p-3">
                                <h5 className="mb-3">Investor Overview</h5>
                                <HighchartsReact
                                    highcharts={Highcharts}
                                    options={this.getInvestorPieOptions(stats)} />
                            </Neo.Card>

                            <Neo.Card className="dashboard-chart-card p-3">
                                <h5 className="mb-3">Pending Approvals</h5>
                                <HighchartsReact
                                    highcharts={Highcharts}
                                    options={this.getPendingBarOptions(stats)} />
                            </Neo.Card>
                        </Neo.GridLayout>
                    </>
                )}
            </div>
        );
    }

    private getInvestorPieOptions(stats: NonNullable<AdminDashboardVM["stats"]>): Highcharts.Options {
        const inactive = stats.totalInvestors - stats.activeInvestors;
        return {
            chart: { type: "pie", backgroundColor: "transparent", height: 320 },
            title: { text: undefined },
            plotOptions: {
                pie: {
                    innerSize: "60%",
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        format: "<b>{point.name}</b>: {point.y}",
                        style: { fontSize: "12px", textOutline: "none", fontWeight: "normal" }
                    },
                    showInLegend: true
                }
            },
            legend: { align: "center", verticalAlign: "bottom", layout: "horizontal" },
            series: [{
                type: "pie",
                name: "Investors",
                data: [
                    { name: "Active", y: stats.activeInvestors, color: "#198754" },
                    { name: "Inactive", y: inactive > 0 ? inactive : 0, color: "#6c757d" },
                    { name: "Recent (30d)", y: stats.recentRegistrations, color: "#0d6efd" }
                ]
            }],
            credits: { enabled: false }
        };
    }

    private getPendingBarOptions(stats: NonNullable<AdminDashboardVM["stats"]>): Highcharts.Options {
        return {
            chart: { type: "bar", backgroundColor: "transparent", height: 320 },
            title: { text: undefined },
            xAxis: {
                categories: ["Documents", "Banking Auth", "Changes"],
                labels: { style: { fontSize: "13px" } }
            },
            yAxis: {
                min: 0,
                title: { text: "Count" },
                allowDecimals: false
            },
            plotOptions: {
                bar: {
                    borderRadius: 4,
                    dataLabels: { enabled: true, style: { fontSize: "12px", textOutline: "none" } }
                }
            },
            legend: { enabled: false },
            series: [{
                type: "bar",
                name: "Pending",
                data: [
                    { y: stats.pendingDocuments, color: "#0d6efd" },
                    { y: stats.pendingBankingAuth, color: "#ffc107" },
                    { y: stats.pendingChanges, color: "#0dcaf0" }
                ]
            }],
            credits: { enabled: false }
        };
    }
}