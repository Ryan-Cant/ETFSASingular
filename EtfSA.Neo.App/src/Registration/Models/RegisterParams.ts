import { ModelBase, NeoModel } from '@singularsystems/neo-core';
import { OtpState } from './Enums/OtpState';

@NeoModel
export default class RegisterParams extends ModelBase {

    public otpState: number = OtpState.None;

    public otpSuccess: boolean = false;

    public registerState: number = 1;

}
