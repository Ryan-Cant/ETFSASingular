import { observable, action } from 'mobx';
import { Utils } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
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

/**
 * Contains logic about the layout of the app. E.g. screensize, theme etc.
 * Use AppLayout.current for the singleton instance.
 */
@injectable()
export default class AppLayout {

    @observable.ref
    public currentScreenSize = ScreenSize.Medium;

    @observable.ref
    public isScrollTop = true;

    public get sidebarType() {
        return (Views.ViewBase.currentView as unknown as IETViewBase)?.sidebarType ?? "menu";
    }

    public get showHeader() {
        return !(Views.ViewBase.currentView as unknown as IETViewBase)?.hideHeader;
    }

    //These below states are set on the app layout. During the registration process, values need to be adjusted on the sidebar 
    //and so when a component is mounted, it sets which state the user is on via the app layout
    @observable.ref
    public currentRegistrationState?: RegistrationState.PersonalDetails | RegistrationState.AccountType | RegistrationState.Identification | RegistrationState.PoliticalSensitivity | RegistrationState.ProofOfResidence | RegistrationState.BankDetails | RegistrationState.TaxDetails | RegistrationState.Mandate

    @observable.ref
    public TotalRegistrationState?: RegistrationState.Mandate

    @observable.ref
    public CurrentRegistrationStateString?: "Personal Details" | "Account Type" | "Identification" | "Political Sensitivity" | "Proof of residence" | "Bank details" | "3rd party bank details" | "Tax details" | "Mandate" | "Completion"

    @observable.ref
    public TotalRegistrationStateString?: "Account Type" | "Identification" | "Political Sensitivity" | "Proof of residence" | "Bank details" | "3rd party bank details" | "Tax details" | "Mandate" | "Completion"

    constructor() {
        window.addEventListener("resize", this.onWindowResize.bind(this));
        
        document.addEventListener("scroll", () => {
            // This event is fired a lot, which is why we are using peek().
            if ((window.scrollY === 0) !== Utils.peek(this, "isScrollTop")) {
                this.isScrollTop = window.scrollY === 0;
            }
        });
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

        this.setContentHeight()
    }

    private header?: HTMLDivElement;
    private footer?: HTMLDivElement;
    private contentPanel?: HTMLDivElement;

    public setup() {
        this.header = document.getElementById("header-panel") as HTMLDivElement;
        this.footer = document.getElementById("footer-panel") as HTMLDivElement;
        this.contentPanel = document.getElementById("content-panel") as HTMLDivElement;

        this.onWindowResize();
    }

    public setContentHeight() {
        if (this.contentPanel) {
            let headerHeight = 0;
            if (this.header) {
                headerHeight = this.header.clientHeight + parseInt(window.getComputedStyle(this.header).marginBottom);
            }
            this.contentPanel.style.minHeight = (window.innerHeight - headerHeight - this.footer!.clientHeight) + "px";
        }
    }
}