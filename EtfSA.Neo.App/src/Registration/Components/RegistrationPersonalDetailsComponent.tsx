import React from 'react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel, List, NotifyUtils, Data } from '@singularsystems/neo-core';
import { NotificationDuration } from '../../App/Models/Enums/NotificationDuration';
import { AppService, Types } from '../../App/Services/AppService';
import Registration from '../Models/Registration';
import { injectable } from 'inversify';
import OTPComponent, { OTPComponentVM } from './OTPComponent';


export interface IRegistrationPersonalDetailsComponentProps {
    viewModel: RegistrationPersonalDetailsComponentVM;
}

@injectable()
@NeoModel
export class RegistrationPersonalDetailsComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private etfSAApiClient = AppService.get(Types.ApiClients.EtfSAApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public registration = new Registration();
    public OTPComponentVM = new OTPComponentVM(this.taskRunner);

    public register = () => this.taskRunner.run(async () => {

        if (this.registration.cellphoneOtp) {
            this.registration.otpTypeId = 1;
        } else {
            this.registration.otpTypeId = 2;
        }

        var response = await this.etfSAApiClient.doRegistration(this.registration.toJSObject());
        if (response.data !== null) {
            if (response.data.success) {
                this.notifications.addSuccess("Registration Successful", "You have been successfully registered", NotificationDuration.Standard);
            }
            else {
                this.notifications.addDanger("Sign Up Error", "validation error", NotificationDuration.Standard);
            }
        }
    }).catch((ex: string) => {
        this.notifications.addDanger("Sign Up Error", "An error has occurred", NotificationDuration.Standard);
    })

    public switchOTP(emailOTP: boolean) {
        this.registration.emailOtp = false;
        this.registration.cellphoneOtp = false;
        if (emailOTP) {
            this.registration.emailOtp = true;
        }
        else {
            this.registration.cellphoneOtp = true;
        }
    }

}

@observer
export default class RegistrationPersonalDetailsComponent extends React.Component<IRegistrationPersonalDetailsComponentProps> {


    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = "1"
        this.appLayout.TotalRegistrationState = "8"
        this.appLayout.TotalRegistrationStateString = "Account Type"
        this.appLayout.CurrentRegistrationStateString = "Personal Details"
    }

    public render() {

        const viewModel = this.props.viewModel;

        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card title="Personal Information" className={"personalInfoLabels"} >
                            <Neo.GridLayout md={2} lg={3}  >
                                <Neo.FormGroup bind={viewModel.registration.meta.firstName} label={"Name"} />
                                <Neo.FormGroup bind={viewModel.registration.meta.surname} />
                            </Neo.GridLayout>
                        </Neo.Card>
                        <Neo.Card title="Contact Information" className={"personalInfoLabels"}>

                            <Neo.GridLayout md={2} lg={3}>
                                <Neo.FormGroup bind={viewModel.registration.meta.emailAddress} label={"E-mail address"} />
                                <Neo.FormGroup bind={viewModel.registration.meta.cellphone} />
                            </Neo.GridLayout>
                        </Neo.Card>
                        <Neo.Card title="Security" className={"personalInfoLabels"}>
                            <Neo.GridLayout md={2} lg={3}>
                                <Neo.FormGroup bind={viewModel.registration.meta.password} input={{ type: "password" }} />
                                <Neo.FormGroup bind={viewModel.registration.meta.renterPassword} input={{ type: "password" }} label={"Re-enter password"} />
                            </Neo.GridLayout>
                        </Neo.Card>

                        <Neo.Card title="Where would you like to receive your OTP?">

                            <Neo.GridLayout md={2} lg={3}>
                                <Neo.Input bind={viewModel.registration.meta.cellphoneOtp} input={{ type: "checkbox" }} label={"Cellphone"} onClickCapture={() => viewModel.switchOTP(false)} />
                                <Neo.Input bind={viewModel.registration.meta.emailOtp} input={{ type: "checkbox" }} label={"E-mail"} onClickCapture={() => viewModel.switchOTP(true)} />
                            </Neo.GridLayout>

                            <div className="col-md-8">
                                <Neo.Button className="NextStep" onClick={() => viewModel.register()} disabled={!viewModel.registration.isValid}>NEXT STEP</Neo.Button>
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
