import * as React from 'react';
import { BrowserRouter } from 'react-router-dom';
import { NotifyUtils } from '@singularsystems/neo-core';
import { Neo, Routing, Views } from '@singularsystems/neo-react';
import { Observer } from 'mobx-react';
import './Styles/App.scss';
import Sidebar from './App/Components/Sidebar';
import HeaderPanel from './App/Components/HeaderPanel';
import RouteView from './App/Components/RouteView';
import Footer from './App/Components/Footer';
import { AppService, Types } from './App/Services/AppService';

export default class App extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);
    private config = AppService.get(Types.Config);

    public render() {

        const layout = this.appLayout;
        return (
            <BrowserRouter basename={this.config.baseUrl} getUserConfirmation={Routing.PageLeaveHandler.showNavigationConfirmation}>
                <main>
                    <div className={"app-container"}>

                        {/* Left menu panel */}
                        <Sidebar />

                        {/* Top header panel */}
                        <HeaderPanel />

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

                        {/* Page Footer */}
                        <Footer />

                        <Neo.ModalContainer />
                        <Neo.ToastContainer notificationStore={NotifyUtils.store} />
                        <Neo.TooltipProvider />
                    </div>
                </main>
            </BrowserRouter >
        );
    }
}