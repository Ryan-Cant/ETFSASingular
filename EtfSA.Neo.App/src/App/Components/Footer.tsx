import React from 'react';
import { Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { AppService, Types } from '../Services/AppService';
import customDivider from "../assets/img/curved-path.svg";
import investorHubLogo from "../assets/img/etf-sa-investor-hub-logo.png";
import investorHubLogo2x from "../assets/img/etf-sa-investor-hub-logo@2x.png";
import investorHubLogo3x from "../assets/img/etf-sa-investor-hub-logo@3x.png";

@observer
export default class Footer extends React.Component {

    private appLayout = AppService.get(Types.Services.AppLayout);

    public render() {

        const layout = this.appLayout;
        const globalTask = Views.ViewBase.currentView ? Views.ViewBase.currentView.taskRunner : undefined;
        return (
            <div>
                {layout.sideBarState === "login" &&
                    <div className="app-footer-wrapper-login">
                        <img src={customDivider} alt="custom-divider-login" className="customDivider-login" />
                        <div className="app-footer-login">
                            <span>© 2021 ETFSA. All rights reserved.</span>
                            <img
                                src={investorHubLogo}
                                srcSet={`${investorHubLogo2x}, ${investorHubLogo3x}`}
                                alt="etfSA Investor Hub logo" className="investor-hub-logo-login" />
                            <span>Disclaimer | Privacy Policy</span>
                        </div>
                    </div>
                }
                {layout.sideBarState === "hidden" &&
                    <div className="app-footer-wrapper-hidden">
                        <img src={customDivider} alt="custom-divider-hidden" className="customDivider-hidden" />
                        <div className="app-footer-hidden">
                            <span>© 2021 ETFSA. All rights reserved.</span>
                            <img
                                src={investorHubLogo}
                                srcSet={`${investorHubLogo2x}, ${investorHubLogo3x}`}
                                alt="etfSA Investor Hub logo" className="investor-hub-logo-hidden" />
                            <span>Disclaimer | Privacy Policy</span>
                        </div>
                    </div>
                }
            </div>

        )
    }
}