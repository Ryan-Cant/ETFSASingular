import React from 'react';
import { Neo } from '@singularsystems/neo-react';
import RegistrationActivationVM from './RegistrationActivationVM';
import { observer } from 'mobx-react';
import Login from '../../App/Views/Security/Login';
import RegisterView from '../../Registration/Views/RegisterView';
import ETViewBase from '../../App/Views/ETViewBase';

class RegistrationActivationParams {
    public token = { required: true, isQuery: true }
}

@observer
export default class RegistrationActivationView extends ETViewBase<RegistrationActivationVM, RegistrationActivationParams> {

    public static params = new RegistrationActivationParams();

    constructor(props: unknown) {
        super("Registration Activation", RegistrationActivationVM, props);
    }

    protected viewParamsUpdated() {
        this.viewModel.setToken(this.viewParams.token.asString());
    }

    public get hideSideBar() {
        return true;
    }

    public render() {
        return (
            <div>
                <section>
                    <div>
                        {this.viewModel.registrationSuccessful &&
                            <div className="registration">
                                <Neo.Card title="Registration Successful" >
                                    <Neo.GridLayout md={1} lg={1}  >
                                        <p>You can now proceed to login</p>
                                        <Neo.Button onClick={() => this.navigation.navigateToView(Login)}>Login Now</Neo.Button>
                                    </Neo.GridLayout>   
                                </Neo.Card>
                            </div>
                        }
                        {!this.viewModel.registrationSuccessful &&
                            <div className="registration">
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