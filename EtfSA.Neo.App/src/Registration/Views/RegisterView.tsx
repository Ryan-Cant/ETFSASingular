import React from 'react';
import { Views } from '@singularsystems/neo-react';
import RegisterVM from './RegisterVM';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../App/Services/AppService';
import RegistrationPersonalDetailsComponent from '../Components/RegistrationPersonalDetailsComponent';
import OTPComponent from '../Components/OTPComponent';
import { OtpState } from '../../Models/Registration/Enums/OtpState';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import AccountTypeComponent from '../Components/AccountTypeComponent';
import IdentificationComponent from '../Components/IdentificationComponent';
import PoliticalSensitivityComponent from '../Components/PoliticalSensitivityComponent';
import ProofOfResidenceComponent from '../Components/ProofOfResidenceComponent';
import BankDetailsComponent from '../Components/BankDetailsComponent';
import TaxDetailsComponent from '../Components/TaxDetailsComponent';
import MandateComponent from '../Components/MandateComponent';
import AccountCreatedComponent from '../Components/AccountCreatedComponent';

class LoginParameter {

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
    }

    public render() {
        return (
            <div className="mainComponents" >
                {this.viewModel.registerParams.registrationState === RegistrationState.PersonalDetails &&
                    <div className="col-md-8">
                        <RegistrationPersonalDetailsComponent viewModel={this.viewModel.registrationPersonalDetailsComponentVM} registerVM={this.viewModel} />
                    </div>
                }
                {this.viewModel.registerParams.otpState !== OtpState.None &&
                    <div className="otpComponent col-md-4">
                        <OTPComponent viewModel={this.viewModel.oTPComponentVM} registerViewParams={this.viewModel} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.AccountType &&
                    <div className="col-md-8">
                        <AccountTypeComponent viewModel={this.viewModel.accountTypeComponentVM} registerVM={this.viewModel} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.Identification &&
                    <div className="col-md-8">
                        <IdentificationComponent
                            taskRunner={this.taskRunner}
                            onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.PoliticalSensitivity &&
                    <div className="col-md-8">
                        <PoliticalSensitivityComponent
                            taskRunner={this.taskRunner}
                            onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.ProofOfResidence &&
                    <div className="col-md-8">
                        <ProofOfResidenceComponent
                            taskRunner={this.taskRunner}
                            onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.BankDetails &&
                    <div className="col-md-8">
                        <BankDetailsComponent
                            taskRunner={this.taskRunner}
                            onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.TaxDetails &&
                    <div className="col-md-8">
                        <TaxDetailsComponent
                            taskRunner={this.taskRunner}
                            onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.Mandate &&
                    <div className="col-md-8">
                        <MandateComponent
                            taskRunner={this.taskRunner}
                            onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                    </div>
                }
                {this.viewModel.registerParams.registrationState === RegistrationState.AccountCreated &&
                    <div className="col-md-8">
                        <AccountCreatedComponent
                            taskRunner={this.taskRunner} />
                    </div>
                }
            </div>
        );
    }
}