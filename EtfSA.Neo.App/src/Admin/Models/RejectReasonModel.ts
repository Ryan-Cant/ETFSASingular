import { Attributes, ModelBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export default class RejectReasonModel extends ModelBase {

    @Rules.Required()
    @Attributes.Display("Reason")
    public reason: string = "";
}
