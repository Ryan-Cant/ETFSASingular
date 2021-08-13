import * as React from 'react';
import { BrowserRouter } from 'react-router-dom';
import { NotifyUtils } from '@singularsystems/neo-core';
import { Neo, Routing, Views } from '@singularsystems/neo-react';
import { Observer } from 'mobx-react';
import './Styles/App.scss';
import Sidebar from './Components/Sidebar';
import HeaderPanel from './Components/HeaderPanel';
import NeoLogo from './assets/img/Neo-charcoal.png';
import RouteView from './Components/RouteView';
import { AppService, Types } from './Services/AppService';
import investorHubLogo from "./assets/img/etf-sa-investor-hub-logo.png";
import investorHubLogo2x from "./assets/img/etf-sa-investor-hub-logo@2x.png";
import investorHubLogo3x from "./assets/img/etf-sa-investor-hub-logo@3x.png";
import customDivider from "./assets/img/curved-path.svg";

export default class App extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);
    private config = AppService.get(Types.Config);

    public render() {

        const layout = this.appLayout;

        return (
            <BrowserRouter basename={this.config.baseUrl} getUserConfirmation={Routing.PageLeaveHandler.showNavigationConfirmation}>
                <main>
                    <div className="app-container">

                        {/* Left menu panel */}
                        <Sidebar />

                        {/* Top header panel */}
                        {/* <HeaderPanel /> */}

                        {/* Right content panel */}
                        <div className="app-right-panel">

                            <Observer>
                                {() => (
                                    <Neo.Loader task={Views.ViewBase.currentView ? Views.ViewBase.currentView.taskRunner : undefined} className="page-loader" showSpinner={false} />
                                )}
                            </Observer>

                            <div className={"app-content-area container" + (layout.pinHeader ? " pinned" : "")}>
                                <React.Suspense fallback={<div>Loading...</div>}>
                                    <RouteView />
                                </React.Suspense>
                            </div>

                        </div>

                        <div className="app-footer-wrapper">
                            <img src={customDivider} alt="custom-divider" className="customDivider" />
                            <div className="app-footer">
                                <span>© 2021 ETFSA. All rights reserved.</span>
                                <img
                                    src={investorHubLogo}
                                    srcSet={`${investorHubLogo2x}, ${investorHubLogo3x}`}
                                    alt="etfSA Investor Hub logo" className="investor-hub-logo" />
                                <span>Disclaimer | Privacy Policy</span>
                            </div>
                        </div>

                        <Neo.ModalContainer />
                        <Neo.ToastContainer notificationStore={NotifyUtils.store} />
                        <Neo.TooltipProvider />
                    </div>
                </main>
            </BrowserRouter >
        );
    }
}