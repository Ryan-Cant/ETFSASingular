import { Attributes, ModelBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export default class EditProgramModel extends ModelBase {

    public serverProgramId: number = 0;

    public programName: string = "";

    @Rules.Required()
    @Attributes.Display("Interval (ms)")
    public intervalMs: number = 0;

    @Attributes.Display("Info")
    public info: string = "";

    @Attributes.Display("Active")
    public activeInd: boolean = false;
}
