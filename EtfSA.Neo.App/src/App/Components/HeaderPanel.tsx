import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { ScreenSize } from '../Services/AppLayout';
import BreadCrumb from './BreadCrumb';
import UserStatus from './UserStatus';
import { observer } from 'mobx-react';
import { AppService, Types } from '../Services/AppService';
import logo from "../assets/img/logo.png";
@observer
export default class HeaderPanel extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);

    public render() {

        const layout = this.appLayout;
        const globalTask = Views.ViewBase.currentView ? Views.ViewBase.currentView.taskRunner : undefined;

        let headerClassName = "app-header-panel-" + this.appLayout.headerState;
        if (layout.pinHeader && layout.currentScreenSize === ScreenSize.Huge) {
            headerClassName += " pinned";
        }
        if (!layout.isScrollTop) {
            headerClassName += " scrolled";
        }

        return (
            <div className={headerClassName}>

                {globalTask && globalTask.isBusy &&
                    <Neo.ProgressBar className="page-progress" progressState={globalTask.progressState} variant={globalTask.options.variant} type="animated" />}

                {this.appLayout.headerState === "login" &&
                    <div className="app-header-login">
                    </div>
                }
                {this.appLayout.headerState === "menu" &&
                    <div className="app-header-menu">
                        <img className="header-logo" src={logo} alt="etfSA logo" />
                    </div>
                }
                {this.appLayout.headerState === "show" &&
                    <div className="app-header-show">
                        <img className="header-logo" src={logo} alt="etfSA logo" />
                    </div>
                }
            </div>

        )
    }
}