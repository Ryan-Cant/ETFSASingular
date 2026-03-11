import { AppServices } from '@singularsystems/neo-core';
import AdminTypes from './AdminTypes';
import AdminRouteService from './AdminRouteService';
import DashboardApiClient from './ApiClients/DashboardApiClient';
import UserManagementApiClient from './ApiClients/UserManagementApiClient';
import MaintenanceApiClient from './Maintenance/MaintenanceApiClient';
import CallCentreApiClient from './ApiClients/CallCentreApiClient';
import SystemApiClient from './ApiClients/SystemApiClient';

const adminModule = new AppServices.Module("Admin", container => {
    // Services
    container.bind(AdminTypes.Services.AdminRouteService).to(AdminRouteService).inSingletonScope();

    // Api Clients
    container.bind(AdminTypes.ApiClients.DashboardApiClient).to(DashboardApiClient).inSingletonScope();
    container.bind(AdminTypes.ApiClients.UserManagementApiClient).to(UserManagementApiClient).inSingletonScope();
    container.bind(AdminTypes.ApiClients.MaintenanceApiClient).to(MaintenanceApiClient).inSingletonScope();
    container.bind(AdminTypes.ApiClients.CallCentreApiClient).to(CallCentreApiClient).inSingletonScope();
    container.bind(AdminTypes.ApiClients.SystemApiClient).to(SystemApiClient).inSingletonScope();
});

export default adminModule;
