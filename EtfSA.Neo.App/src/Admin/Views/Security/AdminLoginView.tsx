import React from 'react';
import { Neo } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import ETViewBase from '../../../Views/ETViewBase';
import AdminLoginVM from './AdminLoginVM';

class AdminLoginParams { }

@observer
export default class AdminLoginView extends ETViewBase<AdminLoginVM, AdminLoginParams> {

    public static params = new AdminLoginParams();

    constructor(props: unknown) {
        super("Admin Login", AdminLoginVM, props);

        this.hideHeader = true;
        this.sidebarType = "main-logo";
    }

    protected viewParamsUpdated() { }

    public render() {
        const loginDetails = this.viewModel.loginDetails;

        return (
            <div className="login-page admin-login-page">
                <section>
                    <div className="login-details-entry public-form-container">
                        <Neo.Form model={loginDetails} onSubmit={() => this.viewModel.signIn()}>
                            <div className="mb-5">
                                <h2>Admin Sign In</h2>
                                <p className="larger-text">
                                    Enter your administrator credentials
                                </p>
                            </div>

                            <Neo.FormGroup bind={loginDetails.meta.userName} />

                            <Neo.FormGroup bind={loginDetails.meta.password} input={{ type: "password" }} />

                            <div className="text-end">
                                <Neo.Button isSubmit>SIGN IN</Neo.Button>
                            </div>
                        </Neo.Form>
                    </div>
                </section>
            </div>
        );
    }
}