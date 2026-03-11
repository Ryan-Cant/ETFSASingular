import React from 'react';
import { NotifyUtils } from '@singularsystems/neo-core';
import { Neo } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../Services/AppService';
import AdminSidebar from './AdminSidebar';
import AdminRouteView from './AdminRouteView';
import HeaderPanel from '../../App/Components/HeaderPanel';
import Footer from '../../App/Components/Footer';

@observer
export default class AdminLayout extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        setTimeout(() => this.appLayout.setup(), 0);
    }

    public render() {

        const layout = this.appLayout;
        const containerAppendStyle = layout.sidebarType === "main-logo" ? " big-sidebar-container" : (layout.sidebarType === "menu" ? " has-side-menu" : "");

        return (
            <main>
                <div className={"app-container admin-container" + containerAppendStyle}>

                    {/* Admin sidebar */}
                    <AdminSidebar />

                    {/* Top header panel */}
                    <HeaderPanel />

                    {/* Right content panel */}
                    <div id="content-panel" className="app-right-panel">
                        <div className="container">
                            <div className="app-content-area">
                                <React.Suspense fallback={<div>Loading...</div>}>
                                    <AdminRouteView />
                                </React.Suspense>
                            </div>
                        </div>
                    </div>

                    {/* Page Footer */}
                    <Footer />

                    <Neo.ModalContainer />
                    <Neo.ToastContainer notificationStore={NotifyUtils.store} />
                    <Neo.TooltipProvider />
                </div>
            </main>
        );
    }
}
