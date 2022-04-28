import React from 'react';
import WithdrawCashVM from './WithdrawCashVM';
import { observer } from 'mobx-react';
import { Neo } from '@singularsystems/neo-react';
import { SimpleBankAccountDetails } from '../Components/BankAccountDetails';
import { ModalUtils } from '@singularsystems/neo-core/dist/Components/Modal/ModalUtils';
import ClickLink from '../../../App/Components/ClickLink';
import OtpInput from 'react-otp-input';
import { Misc, NumberUtils } from '@singularsystems/neo-core';
import '../../../Styles/Registration/OTPComponent.scss';

interface IWithdrawCashProps {
    viewModel: WithdrawCashVM;
}

@observer
export default class WithdrawCash extends React.Component<IWithdrawCashProps> {

    state = { otp: '' };

    handleChange = (otp: string) => {
        this.setState({ otp })
        if (otp.length === 4) {
            this.props.viewModel.currentSale.otp = otp;
        }
    };

    public render() {
        const viewModel = this.props.viewModel;

        return (
            <div className='sell-page'>
                <h3 className='page-header'>{'Withdraw from ' + viewModel.instrumentBalanceDetails!.instrument}</h3>

                <div className='page-container mt-4'>

                    <div className='row justify-content-between'>
                        <div className='col-md-5 offset-md-3'>
                            <Neo.Form style={{padding: '8px'}}>

                                <h4>Total Costs for this Transaction</h4>

                                <label className='withdraw-amount'>Enter an Amount</label>

                                <Neo.FormGroup
                                bind={this.props.viewModel.currentSale.meta.amount} 
                                isReadOnly={viewModel.isWithdrawAll} suppressLabel 
                                numProps={{ format: Misc.NumberFormat.CurrencyDecimals, currencySymbol: "R"}}
                                onChange={() => this.props.viewModel.setTransactionFees()}/>

                                <div className='link'>
                                    <ClickLink onClick={() => viewModel.withdrawAvailableUnits()}>{viewModel.isWithdrawAll ? 'ENTER SPECIFIC AMOUNT' : 'WITHDRAW ALL'}</ClickLink>
                                </div>

                                <div hidden={!viewModel.currentInstrument?.hasTradeCosts}>
                                    <div className='row'>
                                        <div className='col-8'>Brokerage:</div>
                                        <div className='col-4'>{NumberUtils.format(viewModel.currentSale.tradeFees.brokerage, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                                    </div>
                                    <div className='row'>
                                        <div className='col-8'>STRATE:</div>
                                        <div className='col-4'>{NumberUtils.format(viewModel.currentSale.tradeFees.strateFee, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                                    </div>
                                    <div className='row'>
                                        <div className='col-8'>VAT:</div>
                                        <div className='col-4'>{NumberUtils.format(viewModel.currentSale.tradeFees.vat, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                                    </div>
                                    <div className='row'>
                                        <div className='col-8'>Estimated Total Fees:</div>
                                        <div className='col-4'>{NumberUtils.format(viewModel.currentSale.tradeFees.totalFees, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                                    </div>
                                </div>

                                <hr/>

                                <div className='row' style={{paddingBottom: 'Inherit'}}>
                                    <div className='col-8'>Final Amount:</div>
                                    <div className='col-4'>{NumberUtils.format(viewModel.currentSale.amount - viewModel.currentSale.tradeFees.totalFees, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                                </div>

                                <div style={{textAlign: 'right'}}>
                                    <Neo.Button type='button' className='btn btn-primary' disabled={!viewModel.isSubmitable} onClick={() => viewModel.showBankDetails()}>Confirm</Neo.Button>
                                </div>
                            </Neo.Form>
                        </div>
                        <div className='order-first order-md-2 col-md-3 mb-3'>
                            <div>
                                <div className='content-box'>
                                    <label>Available Holdings</label>
                                    <div>{NumberUtils.format(viewModel.instrumentBalanceDetails?.valueAvailable ?? 0, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                                </div>
                            </div>
                        </div>
                    </div>

                    
                </div>

                <Neo.Modal 
                title='Deposit Account Details' 
                bindModel={viewModel.meta.showBankDetailsModal}
                size='lg'
                closeButton={false}>
                {() => (
                    <div className='row'>
                        <div className='col-8 offset-md-4'>
                            <SimpleBankAccountDetails bankAccount={viewModel.bankDetails}/>
                            <div>
                                <div style={{paddingTop: '10px'}}>
                                    <ClickLink onClick={() => this.beginEditBankDetails()}>Edit Bank Details</ClickLink>
                                </div>
                                <div>
                                <Neo.Button className='mt-3' style={{width: '40%'}} onClick={() => { viewModel.sendOtp(); }}>
                                    Submit
                                </Neo.Button>
                                </div>
                            </div>
                        </div>
                    </div>
                )}
                </Neo.Modal>

                

                <Neo.Loader task={this.props.viewModel.taskRunner}>
                    <Neo.Modal 
                    title=''
                    size='lg'
                    show={viewModel.showOtpModal} 
                    onClose={() => this.exitOTP()}
                    closeButton={false}
                    showCancelButton={true}
                    >
                    {() =>
                    <div className="container otp-container">
                        <div className="row mb-2">
                            <div className='col-9 offset-md-3'><strong><h4>One Time Pin (OTP)</h4></strong></div>
                        </div>
                        <div className="row mb-1">
                            <div className='col-9 offset-md-3'>
                                <strong>An OTP has been sent to your {viewModel.isEmail ? `email address (${viewModel.investor!.emailAddress}).` : `cellphone (${viewModel.investor!.cellNo}).`}</strong>
                            </div>
                        </div>
                        <div className="row">
                            <div className="col-9 offset-md-3">
                                <div className='center-otp-input'>
                                    <div className="otpInput">
                                        <OtpInput
                                        value={this.state.otp}
                                        className="form-control"
                                        onChange={this.handleChange}
                                        numInputs={4}
                                        separator={<span></span>}
                                        inputStyle={"otp"}
                                        isInputNum={true}
                                        containerStyle={"otp-container"}
                                        />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div className="row mt-2">
                            <div className="col-md-5 col-sm-8 offset-md-3">
                                <Neo.Button className='btn-block' onClick={() => {this.props.viewModel.setSaleInformation(); this.setState({ otp: '' }); }}>
                                    SUBMIT
                                </Neo.Button>
                            </div>
                        </div>
                        <div className="row mt-2">
                            <div className="col-md-5 offset-md-5">
                                <ClickLink className='link' onClick={() => {this.props.viewModel.sendOtp(true); this.setState({ otp: '' });}}>DID NOT RECEIVE ONE?</ClickLink>
                            </div>
                        </div>
                    </div>
                    }                       
                    </Neo.Modal>
                </Neo.Loader>

                <Neo.Modal
                title={'Withdraw from ' + viewModel.instrumentBalanceDetails?.instrument + ' complete'}
                show={viewModel.showSuccessModal}
                size='lg'
                onClose={() => viewModel.navigateToDashboard(true)}
                closeButton={false}
                acceptButton={{ text: 'GO TO MY DASHBOARD', onClick: () => viewModel.navigateToDashboard(true)}}>
                <div>
                    Your withdrawal has been actioned and will be deposited into the following bank account.

                    <div className='mt-4 mb-4'>
                        <SimpleBankAccountDetails bankAccount={viewModel.bankDetails}/>
                    </div>

                    Contact us for queries and changes.
                </div>
                </Neo.Modal>

            </div>
        );
    }
    
    private beginEditBankDetails() {
        this.props.viewModel.showBankDetailsModal = false;
        ModalUtils.showYesNoDismissible(
            "Cancel Withdrawal",
            <div>
                <p>
                    Please note that your new bank details needs to be verified before you can submit this withdrawal instruction. 
                    Please look out for the verification email from <a href='mailto:hub@etfsa.co.za'>hub@etfsa.co.za. </a>
                    Once received, please reload your withdrawal instruction. Do you want to continue?
                </p>
            </div>,
            () => this.props.viewModel.editBankDetails());
    }

    private async exitOTP() {
        this.props.viewModel.showOtpModal = false;
        if ((await ModalUtils.showYesNo("Cancel Withdrawal", "Are you sure you want to cancel the withdrawal?")) === Misc.ModalResult.No) {
            this.props.viewModel.showOtpModal = true;
        }
    }
}