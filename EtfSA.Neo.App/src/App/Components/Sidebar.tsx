/* tslint:disable:max-classes-per-file */
import React from 'react';
import { Routing, Utils } from '@singularsystems/neo-core';
import { NavLink } from 'react-router-dom';
import { observer } from 'mobx-react';
import { observable } from 'mobx';
import Scrollbar from 'react-custom-scrollbars';
import { AppService, Types } from '../Services/AppService';
import { ScreenSize } from '../Services/AppLayout';
import sidebarBackground from '../../assets/img/logo.png';

@observer
class Sidebar extends React.Component {

    private routeService = AppService.get(Types.Services.RouteService);
    private appLayout = AppService.get(Types.Services.AppLayout);
    private menuContainer: React.RefObject<HTMLDivElement>;

    constructor(props: any) {
        super(props);

        this.menuContainer = React.createRef<HTMLDivElement>();
        this.hideMainMenu = this.hideMainMenu.bind(this);
    }

    public componentDidUpdate() {
        // Position the menu relative to the menu anchor
        if (this.menuContainer.current) {
            if (this.appLayout.currentScreenSize === ScreenSize.Huge) {
                this.menuContainer.current.style.left = "0px";
            }
        }
    }

    private hideMainMenu() {
        this.appLayout.menuVisible = false;
    }

    public render() {
        const layout = this.appLayout;

        return (
            <div ref={this.menuContainer}
                className={"app-left-panel " + (layout.menuVisible ? "show" : "")}
                onMouseLeave={this.hideMainMenu}>
                {layout.sideBarState === "login" &&
                    <div className="sidebar-login">
                        <div className="sidebar-header-login">
                            <img src={sidebarBackground} alt="" />
                            <section className="motto">
                                <p>The home of <br />
                                    Exchange <br />
                                    Traded Funds</p>
                            </section>
                        </div>
                        <div className="sidebar-content-login">
                            {/* Full screen menu */}
                            {layout.currentScreenSize === ScreenSize.Huge &&
                                <Scrollbar height="100%">
                                    <Menu items={this.routeService.routes.menuRoutes} level={1} />
                                </Scrollbar>}

                            {/* Small screen menu */}
                            {layout.currentScreenSize !== ScreenSize.Huge &&
                                <Menu items={this.routeService.routes.menuRoutes} level={1} />}

                        </div>
                    </div>
                }

                {layout.sideBarState === "registration" &&
                    <div className="sidebar-hidden">
                        <div className="sidebar-header-hidden">
                            <p className="oval"> {this.appLayout.currentRegistrationState} / {this.appLayout.TotalRegistrationState}</p>
                            <div className={"sidebar-personalDetails"} >{this.appLayout.CurrentRegistrationStateString}</div>
                            <div className={"sidebar-nextState"}><br /> Next: {this.appLayout.TotalRegistrationStateString}</div>
                        </div>
                    </div>
                }

                {layout.sideBarState === "hidden" &&
                    <div className="sidebar-hidden">
                    </div>
                }

                {layout.sideBarState === "menu" &&
                    <div className="sidebar-menu">
                        <div className="sidebar-header-menu">
                            <img src={sidebarBackground} alt="" />
                        </div>
                        <div className="sidebar-content-menu">
                            {/* Full screen menu */}
                            {layout.currentScreenSize === ScreenSize.Huge &&
                                <Scrollbar height="100%">
                                    <Menu items={this.routeService.routes.menuRoutes} level={1} />
                                </Scrollbar>}

                            {/* Small screen menu */}
                            {layout.currentScreenSize !== ScreenSize.Huge &&
                                <Menu items={this.routeService.routes.menuRoutes} level={1} />}

                        </div>
                    </div>
                }

            </div>
        );
    }
}

interface IMenuItemProps {
    item: Routing.IMenuRoute,
    level: number
};

class Menu extends React.Component<{ items: Routing.IMenuRoute[], level: number }> {

    public render() {

        const menuItemProvider = AppService.get(Types.Neo.Routing.MenuItemProvider);
        const menuItems = menuItemProvider.processRoutes(this.props.items, { collapseSingle: true, hideWhenEmpty: true });

        return (
            <ul className={"menu-level-" + this.props.level}>
                {menuItems.map(item => <MenuItem key={item.path || item.name} item={item} level={this.props.level} />)}
            </ul>
        )
    }
}

@observer
class MenuItem extends React.Component<IMenuItemProps> {

    @observable.ref
    public isExpanded = false;

    constructor(props: IMenuItemProps) {
        super(props);

        if (props.item.children && props.item.expanded) {
            this.isExpanded = true;
        }

        this.onClick = this.onClick.bind(this);
    }

    private onClick(e: React.MouseEvent<HTMLSpanElement, MouseEvent>) {
        if (this.props.item.children) {
            e.stopPropagation();

            this.isExpanded = !this.isExpanded;
        }
    }

    public render() {
        const item = this.props.item;
        const hasChildren = !!item.children;

        return (
            <li>
                <div className={"menu-item" + (hasChildren ? " has-children" : "")}>

                    {item.path ?
                        <NavLink exact={!hasChildren || this.isExpanded} to={item.path}>{item.icon && <i className={"fa-fw " + Utils.getFontAwesomeClass(item.icon)} />} {item.name}</NavLink> :
                        <span onClick={this.onClick}>{item.icon && <i className={"fa-fw " + Utils.getFontAwesomeClass(item.icon)} />} {item.name}</span>
                    }

                    {hasChildren &&
                        <div className={"menu-expander " + (this.isExpanded ? "expanded" : "collapsed")} onClick={this.onClick}>
                            <i className={"fa fa-" + (this.isExpanded ? "angle-down" : "angle-right")} />
                        </div>
                    }
                </div>

                {this.isExpanded && item.children && <Menu items={item.children} level={this.props.level + 1} />}
            </li>)
    }
}

export default Sidebar;