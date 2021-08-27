import { Routing as NeoRouting } from '@singularsystems/neo-core';
import { Routing } from '@singularsystems/neo-react';
import { injectable } from 'inversify';
import { AppService, Types } from './AppService';

import Home from '../Views/Home';
import Login from '../../Identity/Views/Login'

import NotFound from '../Components/404NotFound';
import LoggedOut from '../Views/Security/LoggedOut';
import OidcLoginRedirect from '../Views/Security/OidcLoginRedirect';
import OidcSilentLoginRedirect from '../Views/Security/SilentSignInRedirect';
import SignUpView from '../../Registration/Views/SignUpView';
import { demoMenuItem } from '../Views/Demo/DemoRoutes';

// // TODO: Remove this when it is no longer needed.
// import { demoMenuItem } from '../Views/Demo/DemoRoutes';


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
                // name: "Home", path: '/', component: Home, icon: "home", allowAnonymous: true
            // }, 
            demoMenuItem,
            {
                name: "Login", path: '/', component: Login, icon: "user", allowAnonymous: true
            }, 
            {
                name: "Sign Up", path: '/signUp', component: SignUpView, icon: "user", allowAnonymous: true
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
        ]
    }
}