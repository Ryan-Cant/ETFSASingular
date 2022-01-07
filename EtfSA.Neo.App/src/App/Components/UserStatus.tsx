import React from "react";
import { AppService, Types } from "../../Services/AppService";
import DownArrow from "../../assets/img/down-arrow-icon.svg";
import { observable } from "mobx";
import { observer } from "mobx-react";
import Popover from './Popover';
import ContactUsView from "../../Views/ContactUsView";

@observer
export default class UserStatus extends React.Component {

    private authService = AppService.get(Types.Neo.Security.AuthenticationService);
    private navigation = AppService.get(Types.Neo.Routing.NavigationHelper);
    private investorService = AppService.get(Types.Services.CurrentInvestorService);

    @observable
    private showPopover = false;

    private containerRef = React.createRef<HTMLDivElement>();

    constructor(props: any) {
        super(props);

        this.hideCard = this.hideCard.bind(this);
        this.logoutClicked = this.logoutClicked.bind(this);
    }

    private logoutClicked(e: React.MouseEvent) {
        this.authService.beginSignOut();
    }

    private hideCard(e: MouseEvent) {
        const parent = (e.target as HTMLElement).closest(".app-user-container");
        if (!parent) {
            this.showPopover = false;
        } 
    }

    public render() {
        const user = this.authService.user;
        const isRegistered = !this.investorService.investorData?.mustCompleteRegistration;

        return (
            user && 
            <div>
                <div className="app-user-container" ref={this.containerRef}>

                    {isRegistered &&
                        <i className="fa fa-cog user-settings-icon" onClick={() => this.investorService.toggleAccountInformationPanel()} />}
                    
                    <div className="app-user-header" onClick={e => { this.showPopover = !this.showPopover; }}>
                        <span className="app-user-icon">
                            <i className="fa fa-user" />
                        </span>
                        <span className="app-user-name">
                            {user.displayName}
                        </span>
                        <img alt="arrow" src={DownArrow} className="ml-1" />
                    </div>
                </div>

                {this.showPopover && this.containerRef.current && 
                    <Popover anchorElement={this.containerRef.current} alignment="right" yOffset={30} onHide={() => this.showPopover = false}>
                        {isRegistered && <div className="popover-item" onClick={() => this.investorService.beginShowAccountInformationPanel()}>
                            Personal Details
                        </div>}
                        <div className="popover-item" onClick={() => this.navigation.navigateToView(ContactUsView)}>
                            Need Help?
                        </div>
                        <div className="popover-item" onClick={this.logoutClicked}>
                            Sign Out
                        </div>
                    </Popover>}
            </div>
        )
    }
}