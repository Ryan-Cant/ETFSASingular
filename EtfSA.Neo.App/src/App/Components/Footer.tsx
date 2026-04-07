import React from 'react';
import { observer } from 'mobx-react';
import investorHubLogo from "../../assets/img/ETFSA_On White.png";
import investorHubLogo2x from "../../assets/img/ETFSA_On White@2x.png";
import investorHubLogo3x from "../../assets/img/ETFSA_On White@3x.png";
import { AppService, Types } from '../../Services/AppService';
import DocumentHandler from '../../Services/DocumentHandler';
import { MaintenanceDocumentType } from '../../Models/Base/Enums/MaintenanceDocumentType';
import { Neo } from '@singularsystems/neo-react';

@observer
export default class Footer extends React.Component {

    private taskRunner = AppService.get(Types.Neo.TaskRunner);
    private documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient);

    private downloadMaintenanceDocument(maintenanceDocumentType: MaintenanceDocumentType) {
        this.taskRunner.run("Fetching Document", async () => {
            const response = await this.documentApiClient.fetchPublicMaintenanceDocument(maintenanceDocumentType);
            if (response) {
                DocumentHandler.convertAndDownloadDocument(response, true)
            }
        });
    };    

    public render() {

        return (
            <footer className="app-footer">
                <div className="app-footer-inner">
                    <div className="app-footer-left">
                        <span>© {new Date().getFullYear()} ETFSA. All rights reserved.</span>
                    </div>
                    <div className="app-footer-center">
                        <img
                            src={investorHubLogo}
                            srcSet={`${investorHubLogo2x}, ${investorHubLogo3x}`}
                            alt="etfSA Investor Hub logo"
                            className="footer-logo" />
                    </div>
                    <div className="app-footer-right">
                        <Neo.Button variant="link" className="footer-link" onClick={() => this.downloadMaintenanceDocument(MaintenanceDocumentType.TermsAndConditions)}>T&Cs</Neo.Button>
                        <span className="footer-separator">|</span>
                        <Neo.Button variant="link" className="footer-link" onClick={() => this.downloadMaintenanceDocument(MaintenanceDocumentType.PrivacyPolicy)}>Privacy Policy</Neo.Button>
                    </div>
                </div>
            </footer>
        )
    }
}