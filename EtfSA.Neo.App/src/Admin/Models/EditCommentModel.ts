import { Attributes, ModelBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export default class EditCommentModel extends ModelBase {

    public userCommentId?: number;
    public investorId: number = 0;

    @Rules.Required()
    @Attributes.Display("Call Type")
    public callTypeId: number = 0;

    @Rules.Required()
    @Attributes.Display("Comment")
    public comment: string = "";
}
