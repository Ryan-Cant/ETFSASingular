import React from 'react';
import RegisterVM from './RegisterVM';
import { observer } from 'mobx-react';
import RegistrationPersonalDetailsComponent from './Components/RegistrationPersonalDetailsComponent';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import AccountCreatedComponent from './Components/AccountCreatedComponent';
import ETViewBase from '../ETViewBase';
import '../../Styles/Registration/Register.scss';
import { AppService, Types } from '../../Services/AppService';

@observer
export default class KYCDDRegisterView extends ETViewBase<RegisterVM> {

    private config = AppService.get(Types.Config);
    
    constructor(props: unknown) {
        super("KYCDDRegister", RegisterVM, props);

        this.sidebarType = "none";
    }

    public render() {
        if (this.viewModel.registrationState === RegistrationState.AccountCreated) {
            return <AccountCreatedComponent taskRunner={this.taskRunner} />
        }

        return (
            <div className="register-main-container">
                {this.viewModel.registrationState === RegistrationState.PersonalDetails &&
                    <div>
                        {/* Capture basic details on platform first*/}
                        <RegistrationPersonalDetailsComponent viewModel={this.viewModel.registrationPersonalDetailsComponentVM} registerVM={this.viewModel} />
                    </div>
                }
                {/* Capture the rest through KYC DD*/}
                {this.viewModel.registrationState !== RegistrationState.AccountCreated && this.viewModel.investor.externalRegistrationID &&
                    <iframe
                        src={this.config.KYCDDBaseRegistrationUrl + this.viewModel.investor.externalRegistrationID}
                        title="KYC DD Registration"
                        className="iframe-full-height"
                    ></iframe>
                }
            </div>
        );
    }
}