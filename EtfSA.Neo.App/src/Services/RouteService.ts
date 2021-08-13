import { Routing as NeoRouting } from '@singularsystems/neo-core';
import { Routing } from '@singularsystems/neo-react';
import { injectable } from 'inversify';
import { AppService, Types } from '../App/Services/AppService';

import Home from '../App/Views/Home';
import Login from '../Identity/Views/Login'
import PersonalDetails from '../Registration/Views/PersonalDetailsView'

import NotFound from '../App/Components/404NotFound';
import LoggedOut from '../App/Views/Security/LoggedOut';
import OidcLoginRedirect from '../App/Views/Security/OidcLoginRedirect';
import OidcSilentLoginRedirect from '../App/Views/Security/SilentSignInRedirect';


// TODO: Remove this when it is no longer needed.
import { demoMenuItem } from '../App/Views/Demo/DemoRoutes';


@injectable()
export class RouteService {

    private routeProvider: Routing.RouteProvider;

    constructor(private config = AppService.get(Types.Config)) {

        this.routeProvider = new Routing.RouteProvider(
            this.getMenuRoutes(),
            this.getPureRoutes(),
            NotFound,
        )
    }

    /**
     * Gets the routes provider
     */
    public get routes(): Routing.RouteProvider {
        return this.routeProvider;
    }

    private getMenuRoutes(): NeoRouting.IMenuRoute[] {
        return [
            // {
            //     name: "Home", path: '/', component: Home, icon: "home", allowAnonymous: true
            // },
            // demoMenuItem,
            {
                name: "Login", path: '/Login', component: Login, icon: "user", allowAnonymous: true
            },

        ]
    }

    private getPureRoutes(): NeoRouting.IRoute[] {
        return [
            {
                path: "/OidcLoginRedirect", component: OidcLoginRedirect, allowAnonymous: true
            },
            {
                path: "/OidcSilentLoginRedirect", component: OidcSilentLoginRedirect, allowAnonymous: true
            },
            {
                path: "/loggedout", component: LoggedOut, allowAnonymous: true
            },
            {
                path: "/PersonalDetails", component: PersonalDetails, allowAnonymous:true
            },
        ]
    }
}