import { ModelBase, NeoModel } from '@singularsystems/neo-core';
import { OtpState } from './Enums/OtpState';
import { RegistrationState } from './Enums/RegistrationState';

@NeoModel
export default class RegisterParams extends ModelBase {

    public otpState: number = OtpState.None;

    public otpSuccess: boolean = false;

    public registrationState: number = RegistrationState.PersonalDetails;

    public emailAddress: string = "";

    public cellNo: string = "";

    public firstName: string = "";

    public surname: string = "";

    public password: string = "";

}
