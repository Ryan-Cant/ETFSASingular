import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { ScreenSize } from '../Services/AppLayout';
import BreadCrumb from './BreadCrumb';
import UserStatus from './UserStatus';
import { observer } from 'mobx-react';
import { AppService, Types } from '../Services/AppService';

@observer
export default class HeaderPanel extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);

    constructor(props: any) {
        super(props);

        this.pinHeaderClick = this.pinHeaderClick.bind(this);
    }

    private pinHeaderClick() {
        this.appLayout.pinHeader = !this.appLayout.pinHeader
    }

    public render() {

        const layout = this.appLayout;
        const globalTask = Views.ViewBase.currentView ? Views.ViewBase.currentView.taskRunner : undefined;

        let headerClassName = "app-header-panel";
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

                <div className="app-header">

                    <div id="menu-anchor" className="app-hamburger-container" onClick={layout.showMenu.bind(layout)}>
                        <div className="app-hamburger">
                            <i className="fa fa-bars" />
                        </div>
                    </div>
                    <div className="app-breadcrumb">
                        <BreadCrumb rootItem={{ label: "EtfSA", link: "/" }} /> {" "}
                    </div>
                    <UserStatus />

                    {layout.currentScreenSize === ScreenSize.Huge &&
                        <div className="app-header-thumb text-primary" onClick={this.pinHeaderClick} title="Pin the header to the top">
                            <i className={"fa fa-thumbtack" + (layout.pinHeader ? " fa-rotate-270" : "")} />
                        </div>}

                </div>
            </div>
        )
    }
}