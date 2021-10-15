import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel } from '@singularsystems/neo-core';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';
import Registration from '../../Models/Registration/Registration';
import { injectable } from 'inversify';
import { OTPComponentVM } from './OTPComponent';
import RegisterVM from '../Views/RegisterVM';
import { OtpType } from '../../Models/Registration/Enums/OtpType';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';

export interface IRegistrationPersonalDetailsComponentProps {
    viewModel: RegistrationPersonalDetailsComponentVM;
    registerVM: RegisterVM;
}

@injectable()
@NeoModel
export class RegistrationPersonalDetailsComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public registration = new Registration();
    public OTPComponentVM = new OTPComponentVM(this.taskRunner);

    public switchOTP(emailOTP: boolean) {
        this.registration.emailOtp = emailOTP;
        this.registration.cellphoneOtp = !emailOTP;
    }

}

@observer
export default class RegistrationPersonalDetailsComponent extends React.Component<IRegistrationPersonalDetailsComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.PersonalDetails
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Account Type"
        this.appLayout.CurrentRegistrationStateString = "Personal Details"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";        
    }

    // TODO: This code needs to move to the VM.
    public register() {
        this.props.viewModel.taskRunner.run(async () => {

            if (this.props.viewModel.registration.cellphoneOtp) {
                this.props.viewModel.registration.otpTypeId = OtpType.CellNo;
            } else {
                this.props.viewModel.registration.otpTypeId = OtpType.Email;
            }

            this.props.registerVM.registerParams.cellNo = this.props.viewModel.registration.cellNo;
            this.props.registerVM.registerParams.emailAddress = this.props.viewModel.registration.emailAddress;
            this.props.registerVM.registerParams.firstName = this.props.viewModel.registration.firstName;
            this.props.registerVM.registerParams.surname = this.props.viewModel.registration.surname;
            this.props.registerVM.registerParams.password = this.props.viewModel.registration.password;

            var response = await this.props.viewModel.securityApiClient.register(this.props.viewModel.registration.toJSObject());
            if (response.data) {
                if (response.data.success) {
                    this.props.registerVM.registerParams.otpState = this.props.viewModel.registration.otpTypeId;
                    if (response.data.additionalData) {
                        this.props.registerVM.otpRegistrationVerification.registrationId = parseInt(response.data.additionalData)
                    }
                    if (this.props.registerVM.registerParams.otpSuccess) {
                        this.props.viewModel.notifications.addSuccess("Registration Successful", "You have been successfully registered", NotificationDuration.Standard);
                    }
                } else {
                    this.props.viewModel.notifications.addDanger("Sign Up Error", "validation error", NotificationDuration.Standard);
                }
            }
        }).catch((ex: string) => {
            this.props.viewModel.notifications.addDanger("Sign Up Error", "An error has occurred", NotificationDuration.Standard);
        });
    }

    public render() {

        const viewModel = this.props.viewModel;

        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card title="Personal Information" className={"personalInfoLabels"} disabled={this.props.registerVM.registerParams.otpState !== 0} >
                            <Neo.GridLayout md={2} lg={2}  >
                                <Neo.FormGroup bind={viewModel.registration.meta.firstName} label={"Name"} />
                                <Neo.FormGroup bind={viewModel.registration.meta.surname} />
                            </Neo.GridLayout>
                        </Neo.Card>
                        <Neo.Card title="Contact Information" className={"personalInfoLabels"} disabled={this.props.registerVM.registerParams.otpState !== 0}>

                            <Neo.GridLayout md={2} lg={2}>
                                <Neo.FormGroup bind={viewModel.registration.meta.emailAddress} label={"E-mail address"} />
                                <Neo.FormGroup bind={viewModel.registration.meta.cellNo} />
                            </Neo.GridLayout>
                        </Neo.Card>
                        <Neo.Card title="Security" className={"personalInfoLabels"} disabled={this.props.registerVM.registerParams.otpState !== 0}>
                            <Neo.GridLayout md={2} lg={2}>
                                <Neo.FormGroup bind={viewModel.registration.meta.password} input={{ type: "password" }} />
                                <Neo.FormGroup bind={viewModel.registration.meta.renterPassword} input={{ type: "password" }} label={"Re-enter password"} />
                            </Neo.GridLayout>
                        </Neo.Card>

                        <Neo.Card title="Where would you like to receive your OTP?" disabled={this.props.registerVM.registerParams.otpState !== 0}>

                            <Neo.GridLayout md={2} lg={2}>
                                <Neo.Input bind={viewModel.registration.meta.cellphoneOtp} input={{ type: "checkbox" }} label={"Cellphone"} onClickCapture={() => viewModel.switchOTP(false)} />
                                <Neo.Input bind={viewModel.registration.meta.emailOtp} input={{ type: "checkbox" }} label={"E-mail"} onClickCapture={() => viewModel.switchOTP(true)} />
                            </Neo.GridLayout>

                            <div className="col-md-8">
                                <Neo.Button className="NextStep" onClick={this.register.bind(this)} disabled={!viewModel.registration.isValid || this.props.registerVM.registerParams.otpState !== 0}>NEXT STEP</Neo.Button>
                            </div>

                        </Neo.Card>
                        <div>
                        </div>
                    </div>

                </section>
            </div>
        );
    }
}
