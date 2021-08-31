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

    componentDidMount() {
        this.appLayout.sideBarState = "login";
        this.appLayout.headerState = "login";
        this.appLayout.menuVisible = true;
    }

    public render() {

        return (
            <div>
                <section>
                    <div>
                        <div className="accountSignUp">
                            <Neo.Button className="signUpButton" onClick={() => this.viewModel.register()}>Sign Up</Neo.Button>
                            <label className="accountWording">Don't have an account? {this.viewModel.loginResult.userName} </label>
                        </div>
                    </div>
                </section>

                <section>
                    <div>
                        <Neo.Card title="" className={"loginInfoCard"}>
                            <div className="col-md-12">
                                <h2 style={{ textAlign: 'center', marginLeft: '-330px' }}>Sign in to ETFSA</h2>
                                <p style={{ textAlign: 'center', marginLeft: '-390px' }}>Enter your details below</p>
                            </div>

                            <label style={{ marginLeft: "30%" }}>Username</label>
                            <Neo.Input bind={this.viewModel.login.meta.userName} style={{ width: "448px", marginLeft: "30%" }} />

                            <Neo.Button variant="link" className="forgotPassword" >Forgot Password?</Neo.Button>
                            <label style={{ marginLeft: "30%" }}>Password</label>
                            <Neo.Input bind={this.viewModel.login.meta.password} input={{ type: "password" }} style={{ width: "448px", marginLeft: "30%" }} />

                                    <Neo.Button className="signInButton" onClick={() => this.viewModel.signIn()}>SIGN IN</Neo.Button>

                            <div>
                            </div>
                        </Neo.Card>
                    </div>

                </section>
            </div>
        );
    }
}