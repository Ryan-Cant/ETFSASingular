import React from 'react';
import { NotifyUtils } from '@singularsystems/neo-core';
import { Neo } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../Services/AppService';
import AdminSidebar from './AdminSidebar';
import AdminRouteView from './AdminRouteView';

@observer
export default class AdminLayout extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);

    public render() {

        const layout = this.appLayout;
        const containerAppendStyle = layout.sidebarType === "main-logo" ? " big-sidebar-container" : (layout.sidebarType === "menu" ? " has-side-menu" : "");

        return (
            <div className={"admin-layout" + containerAppendStyle}>

                {/* Admin sidebar */}
                <AdminSidebar />

                {/* Content panel */}
                <div className="app-right-panel">
                    <div className="app-content-area">
                        <React.Suspense fallback={<div>Loading...</div>}>
                            <AdminRouteView />
                        </React.Suspense>
                    </div>
                </div>

                <Neo.ModalContainer />
                <Neo.ToastContainer notificationStore={NotifyUtils.store} />
                <Neo.TooltipProvider />
            </div>
        );
    }
}
