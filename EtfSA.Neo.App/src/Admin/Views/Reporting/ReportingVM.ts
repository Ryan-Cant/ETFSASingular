import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../../Services/AppService';

@NeoModel
export default class ReportingVM extends Views.ViewModelBase {

    public reportingUrl: string = '';

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        config = AppService.get(Types.Config),
    ) {
        super(taskRunner);
        this.reportingUrl = `${config.apiPath}/reporting`;
    }
}
