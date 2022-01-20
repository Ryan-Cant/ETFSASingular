import React from "react";
import { AppService, Types } from "../../Services/AppService";
import DownArrow from "../../assets/img/down-arrow-icon.svg";
import { observable } from "mobx";
import { observer } from "mobx-react";
import Popover from './Popover';
import ContactUsView from "../../Views/ContactUsView";
import InfoPanel, { InfoPanelController } from "./InfoPanel";
import { Neo } from "@singularsystems/neo-react";

@observer
export default class UserStatus extends React.Component {

    private authService = AppService.get(Types.Services.AppAuthenticationService);
    private navigation = AppService.get(Types.Neo.Routing.NavigationHelper);
    private investorService = AppService.get(Types.Services.CurrentInvestorService);

    private userInfoPanelController = new InfoPanelController();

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
        const user = this.authService.user,
            userInfo = user?.userInfo;
        const isRegistered = !this.investorService.investorData?.mustCompleteRegistration;

        return (
            user && 
            <div>
                <div className="app-user-container">

                    {isRegistered &&
                        <i className="fa fa-cog user-settings-icon" onClick={() => this.investorService.toggleAccountInformationPanel()} />}
                    
                    <div className="app-user-header" onClick={e => { this.showPopover = !this.showPopover; }} ref={this.containerRef}>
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
                        {isRegistered && <div className="popover-item" onClick={() => this.userInfoPanelController.showInfoPanel()}>
                            Personal Details
                        </div>}
                        <div className="popover-item" onClick={() => this.navigation.navigateToView(ContactUsView)}>
                            Need Help?
                        </div>
                        <div className="popover-item" onClick={this.logoutClicked}>
                            Sign Out
                        </div>
                    </Popover>}

                <InfoPanel controller={this.userInfoPanelController} arrowAnchorSelector=".app-user-icon">
                    <div className="info-panel-content">
                        <h4>Personal Details</h4>
                        
                        {userInfo &&
                            <div>
                                <Neo.FormGroup display={userInfo.meta.userName} />
                                <Neo.FormGroup display={userInfo.meta.fullName} />
                                <Neo.FormGroup display={userInfo.meta.emailAddress} />
                            </div>}  
                    </div>
                </InfoPanel>
            </div>
        )
    }
}