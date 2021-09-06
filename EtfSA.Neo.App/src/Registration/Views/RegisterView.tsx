import React from 'react';
import { Views } from '@singularsystems/neo-react';
import RegisterVM from './RegisterVM';
import { observer } from 'mobx-react';
import '../Styles/Register.scss';
import { AppService, Types } from '../../App/Services/AppService';
import RegistrationPersonalDetailsComponent from '../Components/RegistrationPersonalDetailsComponent';
import OTPComponent from '../Components/OTPComponent';
import { OtpState } from '../Models/Enums/OtpState';

@observer
export default class RegisterView extends Views.ViewBase<RegisterVM> {

    constructor(props: unknown) {
        super("Register", RegisterVM, props);
    }
    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public render() {
        return (
            <div className="mainComponents" >
                <div className="col-md-8" style={{display: "inline-block", marginLeft: "10%"}}>
                    <RegistrationPersonalDetailsComponent viewModel={this.viewModel.registrationPersonalDetailsComponentVM} registerVM={this.viewModel} />
                </div>
                {this.viewModel.registerParams.otpState !== OtpState.None &&
                <div className="otpComponent col-md-4" style={{}}>
                    <OTPComponent viewModel={this.viewModel.oTPComponentVM} registerViewParams={this.viewModel} />
                </div> 
                }

            </div>
        );
    }
}