import React from 'react';
import RegisterVM from './RegisterVM';
import { observer } from 'mobx-react';
import RegistrationPersonalDetailsComponent from './Components/RegistrationPersonalDetailsComponent';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import AccountCreatedComponent from './Components/AccountCreatedComponent';
import ETViewBase from '../ETViewBase';
import '../../Styles/Registration/Register.scss';

@observer
export default class KYCDDRegisterView extends ETViewBase<RegisterVM> {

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
                {this.viewModel.registrationState !== RegistrationState.AccountCreated && this.viewModel.investor.clientURL &&
                    <iframe
                        src={this.viewModel.investor.clientURL}
                        title="KYC DD Registration"
                        className="iframe-full-height"
                    ></iframe>
                }
            </div>
        );
    }
}