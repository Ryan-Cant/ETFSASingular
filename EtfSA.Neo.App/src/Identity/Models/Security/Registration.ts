import { Attributes, ModelBase, NeoModel, Rules, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class Registration extends ModelBase {

    public Guid: string = ""

    @Rules.Required()
    public firstName: string = "";

    @Rules.Required()
    public surname: string = "";

    @Rules.Required()
    @Rules.EmailAddress()
    public emailAddress: string = "";
    
    @Rules.Required()
    @Attributes.OnChanged<Registration>(c => c.validCellPhone)
    public cellphone: string = "";

    @Rules.Required()
    public password: string = "";

    @Rules.Required()
    public renterPassword: string = "";

    public cellphoneOtp: boolean = false;

    public emailOtp: boolean = false;

    public otpTypeId: number = 0;

    protected addBusinessRules(rules: Validation.Rules<this>) {

        rules.failWhen(registration => registration.renterPassword !== registration.password, "Passwords are not the same");

        rules.failWhen(registration => registration.cellphoneOtp === false && registration.emailOtp === false, "You must select an OTP option.")

        rules.failWhen(registration => registration.validCellPhone(registration.cellphone) === false, "Invalid phone number")
    }

    public validCellPhone(cellphone: string) {

        if (cellphone) {
            var pattern = new RegExp('^([0]|\\+[0-9]{1,3})[0-9]{9}$');
            return pattern.test(cellphone);
        } else {
            return true
        }
    }

}
