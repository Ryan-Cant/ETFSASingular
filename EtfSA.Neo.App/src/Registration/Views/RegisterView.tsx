import React from 'react';
import RegisterVM from './RegisterVM';
import { observer } from 'mobx-react';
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
import ETViewBase from '../../App/Views/ETViewBase';
import { EnumHelper } from '@singularsystems/neo-core';

class LoginParameter {

}

@observer
export default class RegisterView extends ETViewBase<RegisterVM, LoginParameter> {

    public static params = new LoginParameter();

    constructor(props: unknown) {
        super("Register", RegisterVM, props);

        this.sidebarType = "none";
    }

    public render() {
        return (
            <div className="row">
                <div className="col-3">
                    {this.renderSidebar()}
                </div>
                <div className="col-9">
                    <div className="mainComponents" >
                        {this.viewModel.registerParams.registrationState === RegistrationState.PersonalDetails &&
                            <div>
                                <RegistrationPersonalDetailsComponent viewModel={this.viewModel.registrationPersonalDetailsComponentVM} registerVM={this.viewModel} />
                            </div>
                        }
                        {this.viewModel.registerParams.otpState !== OtpState.None &&
                            <div className="otpComponent">
                                <OTPComponent viewModel={this.viewModel.oTPComponentVM} registerViewParams={this.viewModel} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.AccountType &&
                            <div>
                                <AccountTypeComponent viewModel={this.viewModel.accountTypeComponentVM} registerVM={this.viewModel} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.Identification &&
                            <div>
                                <IdentificationComponent
                                    taskRunner={this.taskRunner}
                                    onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.PoliticalSensitivity &&
                            <div>
                                <PoliticalSensitivityComponent
                                    taskRunner={this.taskRunner}
                                    onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.ProofOfResidence &&
                            <div>
                                <ProofOfResidenceComponent
                                    taskRunner={this.taskRunner}
                                    onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.BankDetails &&
                            <div>
                                <BankDetailsComponent
                                    taskRunner={this.taskRunner}
                                    onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.TaxDetails &&
                            <div>
                                <TaxDetailsComponent
                                    taskRunner={this.taskRunner}
                                    onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.Mandate &&
                            <div>
                                <MandateComponent
                                    taskRunner={this.taskRunner}
                                    onRegisterStateChange={state => this.viewModel.registerParams.registrationState = state} />
                            </div>
                        }
                        {this.viewModel.registerParams.registrationState === RegistrationState.AccountCreated &&
                            <div>
                                <AccountCreatedComponent
                                    taskRunner={this.taskRunner} />
                            </div>
                        }
                    </div>
                </div>
            </div>
        );
    }

    private renderSidebar() {
        const viewModel = this.viewModel,
            currentState = viewModel.registerParams.registrationState;

        let nextState = EnumHelper.getItemMetadata(RegistrationState, currentState + 1).display;
        if (!isNaN(parseInt(nextState))) {
            nextState = "Completion";
        }

        const percent = viewModel.registerParams.registrationState / RegistrationState.Mandate;
        const radius = 32;
        const circumference = radius * 2 * Math.PI;
        const offset = circumference - percent * circumference;

        return (
            <div className="register-sidebar">
                <svg className="progress-ring-svg" viewBox="0 0 72 72" width={72} height={72}>
                    <circle 
                        className="progress-ring-main"
                        stroke-width="7"
                        fill="transparent"
                        r="32"
                        cx="36"
                        cy="36"
                    />
                    <circle 
                        className="progress-ring-primary"
                        stroke-width="7"
                        fill="transparent"
                        r="32"
                        cx="36"
                        cy="36"
                        strokeDasharray={`${circumference} ${circumference}`}
                        strokeDashoffset={offset}
                    />
                    <text 
                        className="progress-text" 
                        x="50%" 
                        y="43" 
                        text-anchor="middle">{currentState} / {RegistrationState.Mandate}</text>
                    </svg>

                <div className={"step-header"}>{EnumHelper.getItemMetadata(RegistrationState, currentState).display}</div>
                <div className={"next-step"}>Next: {nextState}</div>
            </div>
        )
    }
}