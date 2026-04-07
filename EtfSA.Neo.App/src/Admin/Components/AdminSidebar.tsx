import React from 'react';
import { Utils } from '@singularsystems/neo-core';
import { Neo } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../Services/AppService';
import AdminTypes from '../AdminTypes';
import { IAdminMenuItem } from '../AdminRouteService';
import eftsaLogo from '../../assets/img/ETFSA_On Black.png';

@observer
export default class AdminSidebar extends React.Component {

    private adminRouteService = AppService.get(AdminTypes.Services.AdminRouteService);
    private routingState = AppService.get(Types.Neo.Routing.GlobalRoutingState);
    private appLayout = AppService.get(Types.Services.AppLayout);

    public render() {
        const menuRoutes = this.adminRouteService.getMenuRoutes();
        const sections = this.groupBySection(menuRoutes);

        return (
            <div className={Utils.joinWithSpaces("sidebar admin-sidebar", this.appLayout.showMobileMenu ? "show" : "")}
                onClick={() => this.appLayout.showMobileMenu = false}>
                <div className="sidebar-overlay" />

                <div className="sidebar-brand">
                    <img src={eftsaLogo} alt="ETFSA Admin" />
                </div>

                <div className="sidebar-menu">
                    {sections.map(section => (
                        <div key={section.name} className="sidebar-section">
                            {section.name &&
                                <div className="sidebar-section-header">
                                    <span>{section.name}</span>
                                </div>}
                            {section.items.map(item => this.renderMenuItem(item))}
                        </div>
                    ))}
                </div>
            </div>
        );
    }

    private groupBySection(items: IAdminMenuItem[]): { name: string; items: IAdminMenuItem[] }[] {
        const sectionMap = new Map<string, IAdminMenuItem[]>();

        for (const item of items) {
            const section = item.section || "";
            if (!sectionMap.has(section)) {
                sectionMap.set(section, []);
            }
            sectionMap.get(section)!.push(item);
        }

        return Array.from(sectionMap.entries()).map(([name, items]) => ({ name, items }));
    }

    private renderMenuItem(menuItem: IAdminMenuItem) {
        const currentRoute = this.routingState.currentRoute;
        const isSelected = currentRoute?.path === menuItem.path;

        return (
            <Neo.Link key={menuItem.path} to={menuItem.path!}>
                <div className={"sidebar-menu-item" + (isSelected ? " active" : "")}>
                    <div className="sidebar-menu-icon">
                        <i className={menuItem.icon && menuItem.icon.startsWith("fas ") ? menuItem.icon : Utils.getFontAwesomeClass(menuItem.icon!)} />
                    </div>
                    <div className="sidebar-menu-name">
                        {menuItem.name}
                    </div>
                </div>
            </Neo.Link>
        );
    }
}
