import React from 'react';
import { Views } from '@singularsystems/neo-react';
import RegisterVM from './RegisterVM';
import { observer } from 'mobx-react';
import '../Styles/Register.scss';
import { AppService, Types } from '../../App/Services/AppService';
import RegistrationPersonalDetailsComponent from '../Components/RegistrationPersonalDetailsComponent';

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
            <div>
                    <RegistrationPersonalDetailsComponent viewModel={this.viewModel.registrationPersonalDetailsComponentVM} />

            </div>
        );
    }
}