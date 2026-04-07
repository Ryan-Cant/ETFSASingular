import { observable, action, makeObservable } from 'mobx';
import { Utils } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import { IETViewBase } from '../Views/ETViewBase';
import { Views } from '@singularsystems/neo-react';

export enum ScreenSize {
    ExtraSmall = 1,
    Small = 2,
    Medium = 3,
    Large = 4,
    ExtraLarge = 5,
    Huge = 6
}

@injectable()
export default class AppLayout {

    public static get globalTaskRunner() {
        return Views.ViewBase.currentView?.taskRunner;
    }

    @observable.ref
    public currentScreenSize = ScreenSize.Medium;

    @observable.ref
    public isScrollTop = true;

    @observable.ref
    public showMobileMenu = false;

    public get sidebarType() {
        // Admin routes manage their own sidebar
        if (window.location.pathname.startsWith("/admin")) {
            return "none";
        }
        return (Views.ViewBase.currentView as unknown as IETViewBase)?.sidebarType ?? "menu";
    }

    public get showHeader() {
        return !(Views.ViewBase.currentView as unknown as IETViewBase)?.hideHeader;
    }

    constructor() {
        window.addEventListener("resize", this.onWindowResize.bind(this));
        
        document.addEventListener("scroll", () => {
            if ((window.scrollY === 0) !== Utils.peek(this, "isScrollTop")) {
                this.isScrollTop = window.scrollY === 0;
            }
        });

        makeObservable(this);
        this.onWindowResize();
    }

    @action
    private onWindowResize() {
        if (window.innerWidth <= 576) {
            this.currentScreenSize = ScreenSize.ExtraSmall;
        } else if (window.innerWidth <= 768) {
            this.currentScreenSize = ScreenSize.Small;
        } else if (window.innerWidth <= 992) {
            this.currentScreenSize = ScreenSize.Medium;
        } else if (window.innerWidth <= 1200) {
            this.currentScreenSize = ScreenSize.Large;
        } else if (window.innerWidth <= 1360) {
            this.currentScreenSize = ScreenSize.ExtraLarge;
        } else {
            this.currentScreenSize = ScreenSize.Huge;
        }
    }
}