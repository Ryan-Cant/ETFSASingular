import { Attributes, ModelBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export default class EditCategoryModel extends ModelBase {

    @Rules.Required()
    @Attributes.Display("Setting Key")
    public settingKey: string = "";

    @Attributes.Display("Description")
    public description: string = "";
}
