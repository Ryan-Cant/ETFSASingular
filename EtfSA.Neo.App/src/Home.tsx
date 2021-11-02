import * as React from 'react';
import { Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { AppService, Types } from './App/Services/AppService';

@observer
export default class Home extends Views.ViewBase {

    constructor(props: unknown) {
        super("", Views.EmptyViewModel, props);
    }

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.sideBarState = "menu";
        this.appLayout.headerState = "show";
        this.appLayout.menuVisible = true;
    }

    private authenticationService = AppService.get(Types.Services.AppAuthenticationService);

    public render() {
        return (
            <div>
                <h2>Home</h2>

                <p>
                    Welcome {this.authenticationService.user!.displayName}
                </p>
            </div>
        )
    }
}