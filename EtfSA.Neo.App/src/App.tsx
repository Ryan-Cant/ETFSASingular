import * as React from 'react';
import { NotifyUtils } from '@singularsystems/neo-core';
import { Neo } from '@singularsystems/neo-react';
import { observer, Observer } from 'mobx-react';
import './Styles/App.scss';
import LeftPanel from './App/Components/LeftPanel';
import HeaderPanel from './App/Components/HeaderPanel';
import RouteView from './App/Components/RouteView';
import Footer from './App/Components/Footer';
import { AppService, Types } from './Services/AppService';
import AppLayout from './Services/AppLayout';
import OTPModal from "./App/Components/OTPModal";

@observer
export default class App extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);

    public render() {

        const layout = this.appLayout;
        const containerAppendStyle = layout.sidebarType === "main-logo" ? " big-sidebar-container" : (layout.sidebarType === "menu" ? " has-side-menu" : "");
        
        return (
            <main>
                <div className={"app-container" + containerAppendStyle}>

                    {/* Left sidebar */}
                    <LeftPanel />

                    {/* Main content area */}
                    <div className="app-main">

                        {/* Top header */}
                        <HeaderPanel />

                        {/* Content panel */}
                        <div className="app-right-panel">

                            <Observer>
                                {() => (
                                    <Neo.Loader task={AppLayout.globalTaskRunner} className="page-loader" showSpinner={false} />
                                )}
                            </Observer>

                            <div className="app-content-area">
                                <React.Suspense fallback={<div>Loading...</div>}>
                                    <RouteView />
                                </React.Suspense>
                            </div>
                        </div>

                        {/* Footer */}
                        <Footer />
                    </div>

                    <Neo.ModalContainer />
                    <Neo.ToastContainer notificationStore={NotifyUtils.store} />
                    <Neo.TooltipProvider />
                    <OTPModal />
                </div>
            </main>
        );
    }
}