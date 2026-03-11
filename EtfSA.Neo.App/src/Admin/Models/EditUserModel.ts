import { Attributes, ModelBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export default class EditUserModel extends ModelBase {

    public userId: number = 0;

    @Rules.Required()
    @Attributes.Display("User Name")
    public userName: string = "";

    @Rules.Required()
    @Attributes.Display("Email")
    public email: string = "";

    @Rules.Required()
    @Attributes.Display("Full Name")
    public fullName: string = "";

    @Attributes.Display("Active")
    public isActive: boolean = true;

    @Attributes.Display("Administrator")
    public administrator: boolean = false;

    public securityGroupIds: number[] = [];
}
