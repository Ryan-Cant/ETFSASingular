/* tslint:disable:max-classes-per-file */
import React from 'react';
import { Routing, Utils } from '@singularsystems/neo-core';
import { Neo } from '@singularsystems/neo-react';
import { Link, NavLink } from 'react-router-dom';
import { observer } from 'mobx-react';
import { observable } from 'mobx';
import { AppService, Types } from '../../Services/AppService';
import { contactUsRoute, dashboardRoute, faqRoute, IAppMenuItem, investorProfileRoute } from '../../Services/RouteService';

@observer
class Sidebar extends React.Component {

    private routeService = AppService.get(Types.Services.RouteService);
    private routingState = AppService.get(Types.Neo.Routing.GlobalRoutingState);

    public render() {

        return (
            <div className="sidebar">
                <div className="sidebar-menu">

                    {this.renderMenuItem(dashboardRoute)}
                    {this.renderMenuItem(investorProfileRoute)}
                    {this.renderMenuItem(faqRoute)}
                    {this.renderMenuItem(contactUsRoute)}
                </div>
            </div>
            
        );
    }

    private renderMenuItem(menuItem: IAppMenuItem) {
        const isSelected = this.routingState.currentRoute?.path === menuItem.path;
        console.log(this.routingState.currentRoute?.path);
        console.log(menuItem.path);

        return (
            <Neo.Tooltip content={menuItem.name} position="right">
                <Link to={menuItem.path!}>
                    <div className={"sidebar-menu-item" + (isSelected ? " active" : "")}>
                        <div className="sidebar-menu-icon">
                            <i className={Utils.getFontAwesomeClass(menuItem.icon!)} /> 
                        </div>
                    </div>
                </Link>
            </Neo.Tooltip>)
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