import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import ForgotPasswordVM from './ForgotPasswordVM';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../App/Services/AppService';

class ForgotPasswordToken {
    public token = {}
}

@observer
export default class ForgotPasswordView extends Views.ViewBase<ForgotPasswordVM, ForgotPasswordToken> {

    public static params = new ForgotPasswordToken();

    constructor(props: unknown) {
        super("Forgot Password", ForgotPasswordVM, props);
    }

    private appLayout = AppService.get(Types.Services.AppLayout);

    protected viewParamsUpdated() {
        this.viewModel.setToken(this.viewParams.token.asString());
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public render() {

        const viewModel = this.viewModel;

        return (
            <div>
                <section>
                    <div className="reset-password">
                        {!viewModel.emailReceived &&
                            <Neo.Card title="Reset Password" >
                                <Neo.Form onSubmit={() => this.viewModel.resetPassword()}>
                                    <Neo.GridLayout md={1} lg={1}  >
                                        <div className="col-md-12">
                                            <p>Please enter the e-mail address you used to register to retrieve your password</p>
                                        </div>
                                        <label>Your Email Address</label>
                                        <Neo.Input bind={viewModel.forgotPassword.meta.emailAddress} />
                                        <Neo.Button disabled={!viewModel.emailReceived && !viewModel.forgotPassword.isValid} isSubmit>Submit</Neo.Button>
                                    </Neo.GridLayout>
                                </Neo.Form>
                            </Neo.Card>
                        }
                        {viewModel.emailReceived &&
                            <Neo.Card title="Update Password" >
                                <Neo.Form onSubmit={() => this.viewModel.updateUserPassword()}>
                                    <Neo.GridLayout md={1} lg={1}  >
                                        <div className="col-md-12">
                                            <p>Please enter your new password below:</p>
                                        </div>                                       
                                        <Neo.FormGroup bind={viewModel.updatePassword.meta.newPassword} input={{ type: "password" }} />                                      
                                        <Neo.FormGroup bind={viewModel.updatePassword.meta.confirmPassword} input={{ type: "password" }} />
                                        <Neo.Button disabled={viewModel.emailReceived && !viewModel.updatePassword.isValid} isSubmit>Submit</Neo.Button>
                                    </Neo.GridLayout>
                                </Neo.Form>
                            </Neo.Card>

                        }
                    </div>
                </section>
            </div>
        );
    }
}