import { Views } from "@singularsystems/neo-react";
import { AppService, Types } from "../Services/AppService";

export default abstract class ETInvestorVMBase extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public currentInvestorService = AppService.get(Types.Services.CurrentInvestorService)) {
        super(taskRunner);
    }

    public get investorInfo () {
        return this.currentInvestorService.investor!;
    }
}