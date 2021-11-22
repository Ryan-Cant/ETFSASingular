import { Views } from "@singularsystems/neo-react";
import { RouteParameterObject } from "@singularsystems/neo-react/dist/Routing/IRouteParameter";

type SidebarType = "main-logo" | "menu" | "none";

export interface IETViewBase {
    readonly hideHeader: boolean;
    readonly sidebarType: SidebarType;
}

export default class ETViewBase<TViewModel extends Views.ViewModelBase, TParams extends RouteParameterObject<TParams> = {}> extends Views.ViewBase<TViewModel, TParams> {

    private _hideHeader = false;
    private _sidebarType: SidebarType = "menu";

    public get hideHeader() {
        return this._hideHeader;
    }
    public set hideHeader(value: boolean) {
        this._hideHeader = value;
    }

    public get sidebarType() {
        return this._sidebarType
    }
    public set sidebarType(value: SidebarType) {
        this._sidebarType = value;
    }
}