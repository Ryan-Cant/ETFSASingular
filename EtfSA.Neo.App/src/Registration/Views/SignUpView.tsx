import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import SignUpVM from './SignUpVM';
import { observer } from 'mobx-react';
import '../Styles/SignUp.scss';
import { AppService, Types } from '../../App/Services/AppService';
import { Validation } from '@singularsystems/neo-core';

@observer
export default class SignUpView extends Views.ViewBase<SignUpVM> {

    constructor(props: unknown) {
        super("Sign Up", SignUpVM, props);
    }
    private appLayout = AppService.get(Types.Services.AppLayout);


    componentDidMount() {
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public render() {
        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card title="Personal Information" className={"personalInfoLabels"} >
                            <Neo.GridLayout md={2} lg={3}  >
                                <Neo.FormGroup bind={this.viewModel.registration.meta.FirstName} label={"Name"} />
                                <Neo.FormGroup bind={this.viewModel.registration.meta.Surname} />
                            </Neo.GridLayout>
                        </Neo.Card>
                        <Neo.Card title="Contact Information" className={"personalInfoLabels"}>

                            <Neo.GridLayout md={2} lg={3}>
                                <Neo.FormGroup bind={this.viewModel.registration.meta.EmailAddress} label={"E-mail address"} />
                                <Neo.FormGroup bind={this.viewModel.registration.meta.Cellphone} />
                            </Neo.GridLayout>
                        </Neo.Card>
                        <Neo.Card title="Security" className={"personalInfoLabels"}>
                            <Neo.GridLayout md={2} lg={3}>
                                <Neo.FormGroup bind={this.viewModel.registration.meta.Password} input={{ type: "password" }} />
                                <Neo.FormGroup bind={this.viewModel.registration.meta.RenterPassword} input={{ type: "password" }} label={"Re-enter password"} />
                            </Neo.GridLayout>
                        </Neo.Card>

                        <Neo.Card title="Where would you like to receive your OTP?">

                            <Neo.GridLayout md={2} lg={3}>
                                <Neo.Input bind={this.viewModel.registration.meta.CellphoneOtp} input={{ type: "checkbox" }} label={"Cellphone"} onClickCapture={() => this.viewModel.switchOTP(false)} />
                                <Neo.Input bind={this.viewModel.registration.meta.EmailOtp} input={{ type: "checkbox" }} label={"E-mail"} onClickCapture={() => this.viewModel.switchOTP(true)} />
                            </Neo.GridLayout>

                            <div className="col-md-8">
                                <Neo.Button className="NextStep" onClick={() => this.viewModel.register()} disabled={!this.viewModel.registration.isValid}>NEXT STEP</Neo.Button>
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