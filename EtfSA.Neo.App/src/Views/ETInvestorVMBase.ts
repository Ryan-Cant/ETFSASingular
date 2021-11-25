import { Views } from "@singularsystems/neo-react";
import { AppService, Types } from "../Services/AppService";

export default abstract class ETInvestorVMBase extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public userProfileService = AppService.get(Types.Services.UserProfileService)) {
        super(taskRunner);
    }

    public get investorInfo () {
        return this.userProfileService.investor!;
    }
}