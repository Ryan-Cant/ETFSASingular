import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import RegistrationActivationVM from './RegistrationActivationVM';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../App/Services/AppService';
import Login from './Login';
import '../Styles/RegistrationActivation.scss';
import RegisterView from '../../Registration/Views/RegisterView';


class RegistrationToken {
    public token = {}
}

@observer
export default class RegistrationActivationView extends Views.ViewBase<RegistrationActivationVM, RegistrationToken> {

    public static params = new RegistrationToken();

    constructor(props: unknown) {
        super("Registration Activation", RegistrationActivationVM, props);
    }

    private appLayout = AppService.get(Types.Services.AppLayout);

    protected viewParamsUpdated() {
        this.viewModel.setToken(this.viewParams.token.asString());
        this.appLayout.sideBarState = "login";
        this.appLayout.headerState = "login";
        this.appLayout.menuVisible = true;
    }

    public render() {
        return (
            <div>
                <section>
                    <div>
                        {this.viewModel.registrationSuccessful &&
                            <div className="registration-successful">
                                <Neo.Card title="Registration Successful" >
                                    <Neo.GridLayout md={1} lg={1}  >
                                        <p>You can now proceed to login</p>
                                        <Neo.Button onClick={() => this.navigation.navigateToView(Login)}>Login Now</Neo.Button>
                                    </Neo.GridLayout>   
                                </Neo.Card>
                            </div>
                        }
                        {!this.viewModel.registrationSuccessful &&
                            <div className="registration-successful">
                                <Neo.Card title="Registration Failed" >
                                    <Neo.GridLayout md={1} lg={1}  >
                                        <p>This link has expired. Try logging in or re-registering</p>
                                        <Neo.Button onClick={() => this.navigation.navigateToView(RegisterView, { userId: 0 as number } )}>Retry Registration</Neo.Button>
                                    </Neo.GridLayout>
                                </Neo.Card>
                            </div>
                        }
                    </div>
                </section>
            </div>
        );
    }
}