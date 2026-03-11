import { AppServices } from '@singularsystems/neo-core';
import AdminRouteService from './AdminRouteService';
import { IDashboardApiClient } from './ApiClients/DashboardApiClient';
import { IUserManagementApiClient } from './ApiClients/UserManagementApiClient';
import { IMaintenanceApiClient } from './Maintenance/MaintenanceApiClient';
import { ICallCentreApiClient } from './ApiClients/CallCentreApiClient';
import { ISystemApiClient } from './ApiClients/SystemApiClient';

const AdminTypes = {
    Services: {
        AdminRouteService: new AppServices.ServiceIdentifier<AdminRouteService>("AdminRouteService"),
    },
    ApiClients: {
        DashboardApiClient: new AppServices.ServiceIdentifier<IDashboardApiClient>("AdminDashboardApiClient"),
        UserManagementApiClient: new AppServices.ServiceIdentifier<IUserManagementApiClient>("AdminUserManagementApiClient"),
        MaintenanceApiClient: new AppServices.ServiceIdentifier<IMaintenanceApiClient>("AdminMaintenanceApiClient"),
        CallCentreApiClient: new AppServices.ServiceIdentifier<ICallCentreApiClient>("AdminCallCentreApiClient"),
        SystemApiClient: new AppServices.ServiceIdentifier<ISystemApiClient>("AdminSystemApiClient"),
    },
};

export default AdminTypes;
