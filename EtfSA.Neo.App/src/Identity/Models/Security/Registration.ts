import { Attributes, ModelBase, NeoModel, Rules, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class Registration extends ModelBase {

    public Guid: string = ""

    @Rules.Required()
    public FirstName: string = "";

    @Rules.Required()
    public Surname: string = "";

    @Rules.Required()
    @Rules.EmailAddress()
    public EmailAddress: string = "";
    
    @Rules.Required()
    @Attributes.OnChanged<Registration>(c => c.validCellPhone)
    public Cellphone: string = "";

    @Rules.Required()
    public Password: string = "";

    @Rules.Required()
    public RenterPassword: string = "";

    public CellphoneOtp: boolean = false;

    public EmailOtp: boolean = false;

    public OTPTypeId: number = 0;

    protected addBusinessRules(rules: Validation.Rules<this>) {

        rules.failWhen(registration => registration.RenterPassword !== registration.Password, "Passwords are not the same");

        rules.failWhen(registration => registration.CellphoneOtp === false && registration.EmailOtp === false, "You must select an OTP option.")

        rules.failWhen(registration => registration.validCellPhone(registration.Cellphone) === false, "Invalid phone number")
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
