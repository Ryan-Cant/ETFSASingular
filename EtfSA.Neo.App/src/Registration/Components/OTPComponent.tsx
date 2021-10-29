import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import OtpInput from 'react-otp-input';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { OtpState } from '../../Models/Registration/Enums/OtpState';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import { OtpType } from '../../Models/Registration/Enums/OtpType';
import Home from '../../Home';

export interface IOTPComponentProps {
    viewModel: OTPComponentVM;
    registerViewParams: RegisterVM;
}

@injectable()
@NeoModel
export class OTPComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications)) {

        super(taskRunner);
    }

    public showResendOTPModal: boolean = false;

}

@observer
export default class OTPComponent extends React.Component<IOTPComponentProps> {

    constructor(props: any) {
        super(props)
        this.dismiss = this.dismiss.bind(this);
        this.sendNewOtp = this.sendNewOtp.bind(this);
        this.checkOTP = this.checkOTP.bind(this);
        this.sendNewOtpQuestion = this.sendNewOtpQuestion.bind(this);
    }

    // TODO: A lot of this code needs to move to the VM.
    public sendNewOtp() {
        this.props.viewModel.taskRunner.run(async () => {
            var response = await this.props.viewModel.securityApiClient.resendOtp(this.props.registerViewParams.otpRegistrationVerification.toJSObject());
            if (response.data) {
                if (response.data.success) {
                    this.sendNewOtpQuestion();
                    this.props.viewModel.notifications.addSuccess("OTP", "OTP Resent", NotificationDuration.Standard);
                } else {
                    this.props.viewModel.notifications.addDanger("OTP", "OTP Resend failed. Please retry", NotificationDuration.Standard);
                }
            }
        });
    }

    public checkOTP() {
        this.props.viewModel.taskRunner.run(async () => {
            var response = await this.props.viewModel.securityApiClient.checkRegistrationOTPVerification(this.props.registerViewParams.otpRegistrationVerification.toJSObject());
            if (response.data) {
                if (response.data.success) {
                    this.props.registerViewParams.registerParams.otpState = OtpState.Email;
                    this.props.viewModel.notifications.addSuccess("OTP", "OTP Entered correctly", NotificationDuration.Standard);
                    this.registerWithEmail();
                } else {
                    this.props.viewModel.notifications.addDanger("OTP", "OTP Incorrect", NotificationDuration.Standard);
                }
            }
        }).catch((ex: string) => {
            this.props.viewModel.notifications.addDanger("OTP", "An error has occurred", NotificationDuration.Standard);
        });
    }

    public async registerWithEmail() {
        this.setRegistrationParameters()
        var response = await this.props.viewModel.securityApiClient.register(this.props.registerViewParams.registration.toJSObject());
        if (response.data)
            if (response.data.success) {
                if (response.data.additionalData) {
                    this.props.registerViewParams.otpRegistrationVerification.registrationId = parseInt(response.data.additionalData);
                }
            } else {
                this.props.viewModel.notifications.addDanger("Sign Up Error", "Validation error", NotificationDuration.Standard);
            }
    }

    public sendNewOtpQuestion() {
        this.props.viewModel.showResendOTPModal = !this.props.viewModel.showResendOTPModal;
    }

    public async setRegistrationParameters() {
        this.props.registerViewParams.registration.firstName = this.props.registerViewParams.registerParams.firstName;
        this.props.registerViewParams.registration.surname = this.props.registerViewParams.registerParams.surname;
        this.props.registerViewParams.registration.emailAddress = this.props.registerViewParams.registerParams.emailAddress;
        this.props.registerViewParams.registration.cellNo = this.props.registerViewParams.registerParams.cellNo;
        this.props.registerViewParams.registration.password = this.props.registerViewParams.registerParams.password;
        this.props.registerViewParams.registration.otpTypeId = OtpType.Email;
    }

    public async fetchInvestor() {
        var response = await this.props.viewModel.investorApiClient.fetchInvestorFromRegistration(this.props.registerViewParams.otpRegistrationVerification.toJSObject());
        if (response.data !== null) {
            this.props.registerViewParams.investor.set(response.data);
            this.props.registerViewParams.registerParams.registrationState = RegistrationState.AccountType;
        } else {
            this.props.viewModel.notifications.addDanger("Fetching Investor", "Fetching investor failed", NotificationDuration.Standard);
        }
    }

    state = { otp: '' };

    handleChange = (otp: string) => {
        this.setState({ otp })
        if (otp.length === 4) {
            this.props.registerViewParams.otpRegistrationVerification.otp = otp;
            this.checkOTP();
        }
    };

    public dismiss() {
        this.props.registerViewParams.registerParams.otpState = OtpState.None;
        this.props.viewModel.navigation.navigateToView(Home);
    }

    public render() {

        return (
            <div>

                <Neo.Modal title="Custom buttons" show={this.props.viewModel.showResendOTPModal} onClose={() => this.props.viewModel.showResendOTPModal = false}
                    buttons={
                        [{ text: "Resend OTP", variant: "success", onClick: this.sendNewOtp }, { text: "Cancel", variant: "danger", onClick: this.sendNewOtpQuestion }]
                    }>
                    “Would you like a new OTP to be re-sent to {this.props.registerViewParams.registerParams.cellNo} ?
                </Neo.Modal>

                {this.props.registerViewParams.registerParams.otpState === OtpState.CellNo &&
                    <div className="otpComponent">
                        <p className="header">One Time Pin (OTP)</p>
                        <p className="subHeader">Sent to your cellphone</p>
                        <div className="otpInput">
                            <OtpInput
                                value={this.state.otp}
                                onChange={this.handleChange}
                                numInputs={4}
                                separator={<span></span>}
                                inputStyle={"otp"}
                                isInputNum={true}
                                containerStyle={"otp-container"}
                            />
                        </div>
                        <Neo.Button variant="link" className="resendLink" onClick={this.sendNewOtpQuestion} hidden={this.props.viewModel.showResendOTPModal} >DID NOT RECEIVE ONE?</Neo.Button>
                    </div>
                }
                {this.props.registerViewParams.registerParams.otpState === OtpState.Email &&
                    <div className="otp-component-email">
                        <p className="email-header">Verify E-mail</p>
                        <p className="email-sub-header">Verify your email address by clicking on the link in the mail sent to you</p>
                        <Neo.Button className="dismiss" onClick={this.dismiss} >DISMISS</Neo.Button>
                    </div>
                }
            </div>

        );
    }
}
