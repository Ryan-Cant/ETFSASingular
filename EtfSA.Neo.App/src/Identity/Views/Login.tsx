import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import LoginVM from './LoginVM';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../App/Services/AppService';
import '../Styles/Login.scss';

@observer
export default class Login extends Views.ViewBase<LoginVM> {

    constructor(props: unknown) {
        super("Login", LoginVM, props);
    }

    private appLayout = AppService.get(Types.Services.AppLayout);


    public render() {

        return (
            <div className="pv-5">
                <section>
                    <div className="row mb-2">
                        <div className="col-md-10 accountSignUp">
                            <Neo.Button className="signUpButton">
                                Sign Up
                            </Neo.Button>
                            <label className="accountWording">Don't have an account? {this.viewModel.loginResult.userName} </label>
                        </div>
                    </div>
                </section>

                <section>
                    <div>
                        <Neo.Card title="">
                            <div className="col-md-12">
                                <h2 style={{ textAlign: 'center', marginLeft: '-80px' }}>Sign in to ETFSA</h2>
                                <p style={{ textAlign: 'center', marginLeft: '-140px' }}>Enter your details below</p>
                            </div>

                            <label style={{ marginLeft: "40%" }}>Username</label>
                            <Neo.Input bind={this.viewModel.login.meta.userName} style={{ textAlign: "center", width: "20%", marginLeft: "40%" }} />

                            <Neo.Button variant="link" className="forgotPassword" >Forgot Password?</Neo.Button>
                            <label style={{ marginLeft: "40%"}}>Password</label>
                            <Neo.Input bind={this.viewModel.login.meta.password} input={{ type: "password" }} style={{ textAlign: "center", width: "20%", marginLeft: "40%" }} />
                            <div className="row mb-2">
                                <div className="col-md-8">
                                    <Neo.Button className="signInButton" onClick={() => this.viewModel.signIn()}>SIGN IN</Neo.Button>
                                </div>
                            </div>
                            <div>
                            </div>
                        </Neo.Card>
                    </div>

                </section>
            </div>
        );
    }
}