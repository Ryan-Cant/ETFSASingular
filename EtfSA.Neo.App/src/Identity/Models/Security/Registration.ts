import { Attributes, ModelBase, NeoModel, Rules, Validation } from '@singularsystems/neo-core';
import { Required } from '@singularsystems/neo-core/dist/Validation/Decorators';

@NeoModel
export default class Registration extends ModelBase {

    public Guid: string = ""
    @Required()
    public FirstName: string = "";
    @Required()
    public Surname: string = "";
    @Required()
    @Rules.EmailAddress()
    public EmailAddress: string = "";
    @Required()
    @Attributes.OnChanged<Registration>(c => c.validCellPhone)
    public Cellphone: string = "";
    @Required()
    public Password: string = "";
    @Required()
    public RenterPassword: string = "";
    public CellphoneOtp: boolean = false;
    public EmailOtp: boolean = false;
    public OTPTypeId: number = 0;

    protected addBusinessRules(rules: Validation.Rules<this>) {

        let complexPhoneNumber: string = '(([+][(]?[0-9]{1,3}[)]?)|([(]?[0-9]{4}[)]?))\s*[)]?[-\s\.]?[(]?[0-9]{1,3}[)]?([-\s\.]?[0-9]{3})([-\s\.]?[0-9]{3,4})';

        rules.failWhen(registration => registration.RenterPassword !== registration.Password, "Passwords are not the same");

        rules.failWhen(registration => registration.CellphoneOtp === false && registration.EmailOtp === false, "You must select an OTP option.")

        rules.failWhen(registration => registration.validCellPhone(registration.Cellphone) === false, "Invalid phone number")
    }

    public validCellPhone(cellphone: string) {

        cellphone = this.Cellphone
        if (cellphone) {
            var pattern = new RegExp('^([0]|\\+[0-9]{1,3})[0-9]{9}$');
            return pattern.test(cellphone);
        } else {
            return true
        }
    }

}
