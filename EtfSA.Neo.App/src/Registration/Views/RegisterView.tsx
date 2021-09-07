import React from 'react';
import { Views } from '@singularsystems/neo-react';
import RegisterVM from './RegisterVM';
import { observer } from 'mobx-react';
import '../Styles/Register.scss';
import { AppService, Types } from '../../App/Services/AppService';
import RegistrationPersonalDetailsComponent from '../Components/RegistrationPersonalDetailsComponent';
import OTPComponent from '../Components/OTPComponent';
import { OtpState } from '../Models/Enums/OtpState';
import { RegistrationState } from '../Models/Enums/RegistrationState';
import AccountTypeComponent from '../Components/AccountTypeComponent';

class LoginParameter {
    public userId = { required: false, isQuery: true };
}

@observer
export default class RegisterView extends Views.ViewBase<RegisterVM, LoginParameter> {

    public static params = new LoginParameter();

    constructor(props: unknown) {
        super("Register", RegisterVM, props);
    }
    private appLayout = AppService.get(Types.Services.AppLayout);

    protected viewParamsUpdated() {
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
        this.viewModel.setUser(this.viewParams.userId.value as number);
    }

    public render() {
        return (
            <div className="mainComponents" >
                {this.viewModel.registerParams.registrationState === RegistrationState.PersonalDetails &&
                    <div className="col-md-8" style={{ display: "inline-block", marginLeft: "10%" }}>
                        <RegistrationPersonalDetailsComponent viewModel={this.viewModel.registrationPersonalDetailsComponentVM} registerVM={this.viewModel} />
                    </div>
                }
                {this.viewModel.registerParams.otpState !== OtpState.None &&
                    <div className="otpComponent col-md-4">
                        <OTPComponent viewModel={this.viewModel.oTPComponentVM} registerViewParams={this.viewModel} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.AccountType &&
                    <div className="col-md-8" style={{ display: "inline-block", marginLeft: "10%" }}>
                        <AccountTypeComponent viewModel={this.viewModel.accountTypeComponentVM} registerVM={this.viewModel} />
                    </div>
                }

            </div>
        );
    }
}