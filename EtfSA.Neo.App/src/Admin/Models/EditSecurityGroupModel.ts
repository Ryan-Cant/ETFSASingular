import { Attributes, ModelBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export default class EditSecurityGroupModel extends ModelBase {

    public securityGroupId: number = 0;

    @Rules.Required()
    @Attributes.Display("Group Name")
    public groupName: string = "";

    @Attributes.Display("Description")
    public description: string = "";

    public roleIds: number[] = [];
}
