import React from 'react';
import { observer } from 'mobx-react';
import { Routing as NeoRouting } from '@singularsystems/neo-core';
import { Neo } from '@singularsystems/neo-react';
import { AppService, Types } from '../../Services/AppService';
import AdminTypes from '../AdminTypes';

@observer
export default class AdminRouteView extends React.Component {

    private adminRouteService = AppService.get(AdminTypes.Services.AdminRouteService);
    private routingState = AppService.get(Types.Neo.Routing.GlobalRoutingState);
    private authService = AppService.get(Types.Services.AppAuthenticationService);

    public render() {
        const menuRoutes = this.adminRouteService.getMenuRoutes();
        const pureRoutes = this.adminRouteService.getRoutes();
        const allRoutes = [...menuRoutes, ...pureRoutes];
        const currentPath = this.routingState.currentRoute?.path;

        // Find matching route
        const matchedRoute = allRoutes.find(r => r.path === currentPath);

        if (matchedRoute) {
            const RouteComponent = matchedRoute.component as React.ComponentType<any>;
            return <RouteComponent />;
        }

        // Default to the first menu route (dashboard)
        if (menuRoutes.length > 0) {
            const DefaultComponent = menuRoutes[0].component as React.ComponentType<any>;
            return <DefaultComponent />;
        }

        return <div>Admin area</div>;
    }
}
