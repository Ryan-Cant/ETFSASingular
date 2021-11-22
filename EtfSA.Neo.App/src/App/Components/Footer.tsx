import React from 'react';
import { observer } from 'mobx-react';
import customDivider from "../../assets/img/divider-bump.png";
import investorHubLogo from "../../assets/img/etf-sa-investor-hub-logo.png";
import investorHubLogo2x from "../../assets/img/etf-sa-investor-hub-logo@2x.png";
import investorHubLogo3x from "../../assets/img/etf-sa-investor-hub-logo@3x.png";

@observer
export default class Footer extends React.Component {

    public render() {

        return (
            <div id="footer-panel" className="app-footer">
                <div className="app-footer-divider">
                    <img src={customDivider} alt="divider"/>
                </div>
                
                <div className="app-footer-content container">
                    <div className="row">
                        <div className="col-6 col-md-4 order-2 order-md-1 col-footer-content ">
                            <span>© {new Date().getFullYear()} ETFSA. All rights reserved.</span>
                        </div>
                        <div className="col-12 col-md-4 order-1 order-md-2 text-center ">
                            <img
                                src={investorHubLogo}
                                srcSet={`${investorHubLogo2x}, ${investorHubLogo3x}`}
                                alt="etfSA Investor Hub logo" className="footer-logo" />
                        </div>
                        <div className="col-6 col-md-4 order-3 text-right col-footer-content">
                            <span>Disclaimer | Privacy Policy</span>
                        </div>
                    </div>
                </div>
            </div>
        )
    }
}