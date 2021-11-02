import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import ForgotPasswordVM from './ForgotPasswordVM';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../App/Services/AppService';

@observer
export default class ForgotPasswordView extends Views.ViewBase<ForgotPasswordVM> {

    constructor(props: unknown) {
        super("Forgot Password", ForgotPasswordVM, props);
    }

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "login";
        this.appLayout.menuVisible = true;
    }


    public render() {

        const viewModel = this.viewModel;

        return (
            <div>
                <section>
                    <div className="reset-password">
                        <Neo.Card title="Reset Password" >
                            <Neo.GridLayout md={1} lg={1}  >
                                <div className="col-md-12">
                                    <p>Please enter the e-mail address you used to register to retrieve your password</p>
                                </div>
                                <label>Your Email Address</label>
                                <Neo.Input bind={viewModel.forgotPassword.meta.emailAddress} />
                                <Neo.Button onClick={() => viewModel.resetPassword.bind(this)} >Submit</Neo.Button>
                            </Neo.GridLayout>
                        </Neo.Card>
                    </div>
                </section>
            </div>
        );
    }
}