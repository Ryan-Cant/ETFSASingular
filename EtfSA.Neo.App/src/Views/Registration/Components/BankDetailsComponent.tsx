import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { ITaskRunner, NeoModel, NotifyUtils } from '@singularsystems/neo-core';
import { AppService, Types } from '../../../Services/AppService';
import { injectable } from 'inversify';
import { RegistrationState } from '../../../Models/Registration/Enums/RegistrationState';
// eslint-disable-next-line
import InvestorBankDetail from '../../../Models/Base/InvestorBankDetail';
import { NotificationDuration } from '../../../Models/Enums/NotificationDuration';
import BankAccountDetails, { ThirdPartyBankAccountDetails } from '../../Investor/Components/BankAccountDetails';
import Investor from '../../../Models/Registration/Investor';

export interface IBankDetailsComponentProps {
    taskRunner: ITaskRunner;
    investor: Investor;
    onRegisterStateChange: (state: RegistrationState) => void;
}

@injectable()
@NeoModel
export class BankDetailsComponentVM extends Views.ViewModelBase {

    constructor(
        private investor: Investor,
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        public investorApiClient = AppService.get(Types.ApiClients.InvestorApiClient),
        public documentApiClient = AppService.get(Types.ApiClients.DocumentApiClient),
        private navigation = AppService.get(Types.Neo.Routing.NavigationHelper)) {

        super(taskRunner);

        this.investorBankDetail = investor.primaryBankDetails ?? new InvestorBankDetail();
        this.investorBankDetail.investorID = investor.investorID;
    }

    public investorBankDetail: InvestorBankDetail;

    public investorThirdPartyBankDetail: InvestorBankDetail | null = null;

    public get addThirdPartyDetails() {
        return this.investorThirdPartyBankDetail !== null;
    }
    public set addThirdPartyDetails(value: boolean) {
        if (value) {
            const investorThirdPartyBankDetail = new InvestorBankDetail();
            investorThirdPartyBankDetail.investorID = this.investor.investorID;
            investorThirdPartyBankDetail.isThirdParty = true;
            this.investorThirdPartyBankDetail = investorThirdPartyBankDetail;
        } else {
            this.investorThirdPartyBankDetail = null;
        }
    }

    public debitOrderAuthorityUploaded: boolean = false;

    public saveErrorOccured: boolean = false;
    
    initialise() {
    }
}

@observer
export default class BankDetailsComponent extends React.Component<IBankDetailsComponentProps> {

    private viewModel = new BankDetailsComponentVM(this.props.investor);

    private updateInvestorBankDetails() {
        this.viewModel.taskRunner.run("Updating Bank Details", async () => {

            if (this.viewModel.investorBankDetail.isValid) {
                var primaryBankDetailResponse = await this.viewModel.investorApiClient.putInvestorBankDetail(this.viewModel.investorBankDetail.toJSObject());
                if (primaryBankDetailResponse.data.success) {
                    NotifyUtils.addSuccess("Success", "You have successfully uploaded your bank details", NotificationDuration.Standard);
                } else {
                    this.viewModel.saveErrorOccured = true;
                }
            }

            if (this.viewModel.investorThirdPartyBankDetail && this.viewModel.debitOrderAuthorityUploaded && this.viewModel.investorThirdPartyBankDetail.isValid) {
                var thirdPartyBankDetailResponse = await this.viewModel.investorApiClient.putInvestorBankDetail(this.viewModel.investorThirdPartyBankDetail.toJSObject());
                if (thirdPartyBankDetailResponse.data.success) {
                    NotifyUtils.addSuccess("Success", "You have successfully uploaded your bank details", NotificationDuration.Standard);
                } else {
                    this.viewModel.saveErrorOccured = true;
                }
            }

            if (!this.viewModel.saveErrorOccured) {
                this.props.onRegisterStateChange(RegistrationState.TaxDetails);
            }
        })
    }

    private checkIfValid() {
        if (this.viewModel.investorBankDetail.isValid && !this.viewModel.addThirdPartyDetails) {
            return false;
        } else if (this.viewModel.investorBankDetail.isValid && this.viewModel.investorThirdPartyBankDetail &&
            this.viewModel.investorThirdPartyBankDetail.isValid && this.viewModel.debitOrderAuthorityUploaded) {
            return false;
        }
        return true;
    }

    public render() {
        const viewModel = this.viewModel;

        return (
            <div>
                <section>
                    <div className="register-bank-details">

                        <h4 className="mt-3">Your bank details</h4>
                        
                        <BankAccountDetails bankAccount={viewModel.investorBankDetail} />

                        <Neo.Checkbox bind={viewModel.meta.addThirdPartyDetails} label={"Would you like to add a 3rd party bank account for debit orders?"} />

                        {viewModel.investorThirdPartyBankDetail &&
                            <div>
                                <h4 className="mt-3">Adding a 3rd party bank account for debit orders</h4>

                                <ThirdPartyBankAccountDetails bankAccount={viewModel.investorThirdPartyBankDetail} />
                            </div>}

                        <div className="my-4">
                            <Neo.Button onClick={this.updateInvestorBankDetails.bind(this)} disabled={this.checkIfValid()} >Next Step</Neo.Button>
                        </div>
                    </div>
                </section>
            </div >
        );
    }
}