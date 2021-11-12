import { observable, action } from 'mobx';
import { Utils } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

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
    public pinHeader = true;

    @observable
    public menuVisible = false;

    @observable.ref
    public currentScreenSize = ScreenSize.Medium;

    @observable.ref
    public isScrollTop = true;

    //These states allow components on the front end to render a different version of the sidebar depending on which screen the user is on
    @observable.ref
    public sideBarState?: "login" | "hidden" | "menu" | "registration" = "menu";

    //These states allow components on the front end to render a different version of the header depending on which screen the user is on
    @observable.ref
    public headerState?: "login" | "show" | "menu" = "show";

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
        window.addEventListener("click", (e) => {

            // Hide the menu on click.
            const anchor = document.getElementById("menu-anchor");
            if (!this.isChildOf(e.target! as Element, anchor!)) {
                this.menuVisible = false;
            }
            
        });
        
        document.addEventListener("scroll", () => {
            // This event is fired a lot, which is why we are using peek().
            if ((window.scrollY === 0) !== Utils.peek(this, "isScrollTop")) {
                this.isScrollTop = window.scrollY === 0;
            }
        });

        this.onWindowResize();
    }

    @action
    private onWindowResize() {
        this.menuVisible = false;
        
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

    public showMenu(e: React.MouseEvent<HTMLDivElement, MouseEvent>) {
        this.menuVisible = !this.menuVisible;
    }

    private isChildOf(element : Element, parent : Element) {
        while (true) {
            if (element === parent) {
                return true;
            }
            if (element.parentElement) {
                element = element.parentElement;
            } else {
                return false;
            }
        }
    }
}