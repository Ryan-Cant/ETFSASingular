import React from 'react';
import { observer } from 'mobx-react';
import { InfoPanel, InfoPanelColumn } from '../../App/Components/InfoPanel';
import { AppService, Types } from '../../Services/AppService';
import { Neo } from '@singularsystems/neo-react';
import UserInformationVM from './UserInformationVM';
import ChangePassword from '../../Models/Security/ChangePassword';
import { OtpType } from '../../Models/Registration/Enums/OtpType';

interface IUserInformationPanelProps {
    
}

@observer
export default class UserInformationPanel extends React.Component<IUserInformationPanelProps> {

    private viewModel = AppService.get(Types.Services.UserInformationVM)

    public render() {
        const viewModel = this.viewModel,
            userInfo = viewModel.userInfo;

        return (
            <div>
                <InfoPanel controller={viewModel.userInfoPanelController} arrowAnchorSelector=".app-user-icon">
                    <InfoPanelColumn name="Home" backToText="Personal Details">
                        <h4>Personal Details</h4>
                            
                        {userInfo &&
                            <div className="mt-3">
                                <Neo.FormGroup display={userInfo.meta.userName} />
                                <Neo.FormGroup display={userInfo.meta.fullName} />
                                <Neo.FormGroup display={userInfo.meta.emailAddress} />
                                <Neo.FormGroup display={userInfo.meta.investorCellNo} />

                                <Neo.FormGroup label="Send all OTP verifications via:" bind={userInfo.meta.displayOtpType} radioList={{ enumType: OtpType, inline: true }} />

                                <Neo.Button className="mt-3" onClick={() => { viewModel.beginChangePassword(); }}>Change Password</Neo.Button>
                            </div>}  
                    </InfoPanelColumn>

                    <InfoPanelColumn name="PasswordDetails" renderBackLink>
                        {viewModel.passwordDetails && this.renderChangePassword(viewModel, viewModel.passwordDetails)}
                    </InfoPanelColumn>
                </InfoPanel>
            </div>
        );
    }

    private renderChangePassword(viewModel: UserInformationVM, details: ChangePassword) {
        return <Neo.Loader task={viewModel.taskRunner}>
            <h4>Change Password</h4>

            <div className="mt-3">
                <Neo.Alert className="mb-3" show={details.passwordError !== null} onHidden={() => details.passwordError = null} variant="danger">
                    <pre>
                        {details.passwordError}
                    </pre>
                </Neo.Alert>

                <Neo.Form model={details} onSubmit={() => viewModel.changePassword()}>

                    <Neo.FormGroup bind={details.meta.oldPassword} input={{ type: "password" }} />
                    <Neo.FormGroup bind={details.meta.newPassword} input={{ type: "password" }} />
                    <Neo.FormGroup bind={details.meta.confirmPassword} input={{ type: "password", showPasswordButton: true }} />

                    <Neo.Button className="mt-3" isSubmit>Change</Neo.Button>
                </Neo.Form>
            </div>
        </Neo.Loader>
    }
}