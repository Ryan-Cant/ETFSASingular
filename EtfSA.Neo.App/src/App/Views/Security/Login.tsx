import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import LoginVM from './LoginVM';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../Services/AppService';
import ForgotPasswordView from '../../../Registration/Views/ForgotPasswordView';

@observer
export default class Login extends Views.ViewBase<LoginVM> {

    constructor(props: unknown) {
        super("Login", LoginVM, props);
    }

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.sideBarState = "login";
        this.appLayout.headerState = "login";
        this.appLayout.menuVisible = true;
    }

    private forgotPassword(){
        this.navigation.navigateToView(ForgotPasswordView);
        this.appLayout.headerState = "show";
        this.appLayout.sideBarState = "hidden";
    }

    public render() {
        const loginDetails = this.viewModel.loginDetails;

        return (
            <div>
                <section>
                    <div>
                        <div className="accountSignUp">
                            <Neo.Button className="signUpButton" onClick={() => this.viewModel.register()}>Sign Up</Neo.Button>
                            <label className="accountWording">Don't have an account?</label>
                        </div>
                    </div>
                </section>

                <section>
                    <div>
                        <Neo.Card title="" className={"loginInfoCard"}>
                            <Neo.Form model={loginDetails} onSubmit={() => this.viewModel.signIn()}>
                                <div className="col-md-12">
                                    <h2 style={{ textAlign: 'center', marginLeft: '-330px' }}>Sign in to ETFSA</h2>
                                    <p style={{ textAlign: 'center', marginLeft: '-390px' }}>Enter your details below</p>
                                </div>

                                <label style={{ marginLeft: "30%" }}>Username</label>
                                <Neo.Input bind={loginDetails.meta.userName} style={{ width: "448px", marginLeft: "30%" }} />

                                <Neo.Button variant="link" className="forgotPassword" onClick={this.forgotPassword.bind(this)} >Forgot Password?</Neo.Button>

                                <label style={{ marginLeft: "30%" }}>Password</label>
                                <Neo.Input bind={loginDetails.meta.password} input={{ type: "password" }} style={{ width: "448px", marginLeft: "30%" }} />

                                <Neo.Button className="signInButton" isSubmit>SIGN IN</Neo.Button>

                            </Neo.Form>
                        </Neo.Card>
                    </div>

                </section>
            </div>
        );
    }
}