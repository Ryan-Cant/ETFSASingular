import { Routing as NeoRouting } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import AdminDashboardView from './Views/Dashboard/AdminDashboardView';
import AdminLoginView from './Views/Security/AdminLoginView';
import UsersView from './Views/Security/UsersView';
import SecurityGroupsView from './Views/Security/SecurityGroupsView';
import MaintenanceView from './Maintenance/MaintenanceView';
import InvestorSearchView from './Views/CallCentre/InvestorSearchView';
import DocumentAuthView from './Views/CallCentre/DocumentAuthView';
import BankingAuthView from './Views/CallCentre/BankingAuthView';
import InvestorChangesView from './Views/CallCentre/InvestorChangesView';
import OperatorCommentsView from './Views/CallCentre/OperatorCommentsView';
import ReportingView from './Views/Reporting/ReportingView';
import SystemSettingsView from './Views/System/SystemSettingsView';
import ServiceScheduleView from './Views/System/ServiceScheduleView';

export interface IAdminMenuItem extends NeoRouting.IMenuRoute {
    section?: string;
    requiredRole?: string;
}

export interface IAdminRoute extends NeoRouting.IRoute {
}

@injectable()
export default class AdminRouteService {

    public getMenuRoutes(): IAdminMenuItem[] {
        return [
            { name: "Dashboard", path: "/admin", component: AdminDashboardView, icon: "fas fa-tachometer-alt", section: "Home" },
            { name: "Maintenance", path: "/admin/maintenance", component: MaintenanceView, icon: "fas fa-cogs", section: "Maintenance" },
            { name: "Users", path: "/admin/users", component: UsersView, icon: "fas fa-users", section: "System" },
            { name: "Security Groups", path: "/admin/security-groups", component: SecurityGroupsView, icon: "fas fa-shield-alt", section: "System" },
            // Call Centre Admin
            { name: "Investors", path: "/admin/call-centre/investors", component: InvestorSearchView, icon: "fas fa-search", section: "Call Centre Admin" },
            { name: "Document Auth", path: "/admin/call-centre/document-auth", component: DocumentAuthView, icon: "fas fa-file-alt", section: "Call Centre Admin" },
            { name: "Banking Auth", path: "/admin/call-centre/banking-auth", component: BankingAuthView, icon: "fas fa-university", section: "Call Centre Admin" },
            { name: "Investor Changes", path: "/admin/call-centre/change-auth", component: InvestorChangesView, icon: "fas fa-exchange-alt", section: "Call Centre Admin" },
            { name: "Operator Comments", path: "/admin/call-centre/comments", component: OperatorCommentsView, icon: "fas fa-comments", section: "Call Centre Admin" },
            // Reports
            { name: "Reports", path: "/admin/reports", component: ReportingView, icon: "fas fa-chart-bar", section: "Reports" },
            // System
            { name: "System Settings", path: "/admin/system/settings", component: SystemSettingsView, icon: "fas fa-sliders-h", section: "System" },
            { name: "Service Schedule", path: "/admin/system/service-schedule", component: ServiceScheduleView, icon: "fas fa-clock", section: "System" },
        ];
    }

    public getRoutes(): IAdminRoute[] {
        return [
            { path: "/admin/login", component: AdminLoginView, allowAnonymous: true },
        ];
    }
}
