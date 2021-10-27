import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { NeoModel } from '@singularsystems/neo-core';
import { AppService, Types } from '../../App/Services/AppService';
import { injectable } from 'inversify';
import RegisterVM from '../Views/RegisterVM';
import { RegistrationState } from '../../Models/Registration/Enums/RegistrationState';
import PoliticalSensitivity from '../../Models/Base/PoliticalSensitivity';
import { YesNo } from '../../Models/Registration/Enums/YesNo';
import { NotificationDuration } from '../../Models/Enums/NotificationDuration';

export interface IPoliticalSensitivityComponentProps {
    viewModel: PoliticalSensitivityComponentVM;
    registerVM: RegisterVM;
}

@injectable()
@NeoModel
export class PoliticalSensitivityComponentVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient),
        public politicalSensitivityApiClient = AppService.get(Types.ApiClients.PoliticalSensitivityApiClient),
        public navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);
    }

    public politicalSensitivity: PoliticalSensitivity = new PoliticalSensitivity();

    public yesNoSelection: YesNo | null = null;

    public agree: boolean = false;

}

@observer
export default class PoliticalSensitivityComponent extends React.Component<IPoliticalSensitivityComponentProps> {

    private appLayout = AppService.get(Types.Services.AppLayout);

    componentDidMount() {
        this.appLayout.currentRegistrationState = RegistrationState.PoliticalSensitivity
        this.appLayout.TotalRegistrationState = RegistrationState.Mandate
        this.appLayout.TotalRegistrationStateString = "Proof of residence"
        this.appLayout.CurrentRegistrationStateString = "Political Sensitivity"
        this.appLayout.sideBarState = "hidden";
        this.appLayout.headerState = "show";
    }

    public putPoliticalSensitivity() {

        this.props.viewModel.taskRunner.run("Saving Political Sensitivity", async () => {

            var response = await this.props.viewModel.politicalSensitivityApiClient.putInvestorPoliticalSensitivity(this.props.viewModel.politicalSensitivity.toJSObject());
            if (response.data) {
                if (response.data.success) {
                    this.props.viewModel.notifications.addSuccess("Political Sensitivity", "You have been successfully updated your political sensitivity", NotificationDuration.Standard);
                    this.props.registerVM.registerParams.registrationState = RegistrationState.ProofOfResidence;
                }
            } else {
                this.props.viewModel.notifications.addDanger("Sign Up Error", "validation error", NotificationDuration.Standard);
            }
        });
    }

    public setPoliticalSensitivity() {
        this.props.viewModel.politicalSensitivity.associatedInd = this.props.viewModel.yesNoSelection === YesNo.Yes;
    }

    public render() {

        const viewModel = this.props.viewModel;
        return (
            <div>
                <section>
                    <div className="persInf">
                        <Neo.Card title="Politically sensitive persons details as follows" className={"politicalsensitivityLabels"} >
                            <Neo.GridLayout md={1} lg={1}  >
                                <p>Domestic Prominent Influential Person (DPIP) or Foreign Prominent Public Official (FPPO) A DPIP is an individual who holds, including in an acting position for a period exceeding 6 (six) months or has held at any time in the preceding 12 (twelve) months, in the Republic of South Africa a prominent public function. </p>
                                <p>A FPPO is an individual who currently holds or has held at any time in the preceding 12 (twelve) months, in any foreign country a prominent public function.</p>
                                <p className="associated-label"> I consider myself to be, or to be associated with a DPIP or FPPO </p>
                                <Neo.FormGroup bind={viewModel.meta.yesNoSelection} suppressLabel={true} radioList={{ enumType: YesNo }} onChange={this.setPoliticalSensitivity.bind(this)} />
                            </Neo.GridLayout>
                        </Neo.Card>

                        <Neo.Card className="political-sensitivities-info" hidden={viewModel.yesNoSelection === YesNo.No || viewModel.yesNoSelection === null}>
                            <Neo.GridLayout md={2} lg={2}  >
                                <Neo.FormGroup bind={viewModel.politicalSensitivity.meta.jurisdiction} />
                                <Neo.FormGroup bind={viewModel.politicalSensitivity.meta.duration} />
                                <Neo.FormGroup bind={viewModel.politicalSensitivity.meta.year} />
                                <Neo.FormGroup bind={viewModel.politicalSensitivity.meta.position} />
                            </Neo.GridLayout>
                        </Neo.Card>

                        <Neo.Card className="notify-etfsa-checkbox">
                            <Neo.Input bind={viewModel.meta.agree} label={"I undertake to notify etfSA in writing if these circumstances change"} disabled={viewModel.yesNoSelection === null} />
                            <div className="col-md-8">
                                <Neo.Button className="next-step" onClick={this.putPoliticalSensitivity.bind(this)} disabled={!viewModel.agree}>NEXT STEP</Neo.Button>
                            </div>
                        </Neo.Card>
                    </div>

                </section>
            </div >
        );
    }
}
