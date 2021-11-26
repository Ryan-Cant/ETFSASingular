import { observer } from 'mobx-react';
import React from 'react';
import PopoverButton from './PopoverButton';
import { AppService, Types } from "../../Services/AppService";

interface IInvestmentSelectionComponentProps {
    hideInvestmentType?: boolean;
}

@observer
export default class InvestmentSelectionComponent extends React.Component<IInvestmentSelectionComponentProps> {

    private userProfileService = AppService.get(Types.Services.UserProfileService);

    public render() {
        const investorInfo = this.userProfileService.investor;

        return investorInfo && (
            <div className="investor-selection-component">
                <div className="investor-type-heading">
                    <div className="investor-type">
                        <span>{investorInfo.investorType} Account</span>
                        <PopoverButton menuItems={[{ text: "No other linked accounts found.", onClick: () => {} }]} />
                    </div>
                    <div className="investor-name">
                        {investorInfo.fullName}
                    </div>
                </div>
                {!this.props.hideInvestmentType && <div className="investment-type-heading">
                    <span>Investment Type</span>
                    <PopoverButton menuItems={[{ text: "Coming soon...", onClick: () => {} }]} />
                </div>}
            </div>
        )
    }
}