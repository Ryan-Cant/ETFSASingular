import React from 'react';
import WithdrawCashVM from './WithdrawCashVM';
import { observer } from 'mobx-react';
import { PortfolioBalance } from '../../../Models/Portfolio/PortfolioBalance';
import { Neo } from '@singularsystems/neo-react';
import BankAccountDetails, { SimpleBankAccountDetails } from '../Components/BankAccountDetails';
import { ModalUtils } from '@singularsystems/neo-core/dist/Components/Modal/ModalUtils';
import ClickLink from '../../../App/Components/ClickLink';

interface IWithdrawCashProps {
    viewModel: WithdrawCashVM;
}

@observer
export default class WithdrawCash extends React.Component<IWithdrawCashProps> {

    constructor(props: IWithdrawCashProps) {
        super(props);      
    }

    public render() {
        const viewModel = this.props.viewModel;      
        var canContinue = viewModel.isSubmitable;
        var otpEntered = "";

        return (
            <div>
                <h3 style={{fontWeight: "bold"}}>Withdraw from {viewModel.instrumentBalanceInfo?.instrument ?? ""}</h3>

                <div className="page-container mt-4">

                    <div className="row">
                        <div className="col-3 d-none d-md-block">
                            left
                        </div>
                        <div className="col-10 col-md-5">
                            <Neo.Form style={{padding: "10px"}}>

                                <h4 style={{paddingBottom: "15px"}}>Total Costs for this Transaction</h4>

                                <label style={{fontWeight: "bold"}}>Enter an Amount</label>

                                <Neo.FormGroup bind={this.props.viewModel.meta.withdrawalAmount} isReadOnly={viewModel.withDrawAll} suppressLabel 
                                numProps={{ formatString: "#,##0.##"}}
                                onBlur={() => this.props.viewModel.setTransactionFees(true)}
                                onChange={() => this.props.viewModel.setTransactionFees()}/>

                                <div style={{textAlign: "right", fontSize: "smaller", fontWeight: "bold"}}>
                                    <ClickLink onClick={() => viewModel.WithdrawAvailableUnits()}>{viewModel.withDrawAll ? "ENTER AMOUNT" : "WITHDRAW ALL"}</ClickLink>
                                </div>

                                <div hidden={!viewModel.hasTradeCosts}>
                                    <div className='row'>
                                        <div className='col-8'>Brokerage: </div>
                                        <div className='col-4' style={{textAlign: "right"}} hidden={!canContinue}>R {viewModel.tradeFees.brokerage} </div>
                                    </div>
                                    <div className='row'>
                                        <div className='col-8'>VAT: </div>
                                        <div className='col-4' style={{textAlign: "right"}} hidden={!canContinue}>R {viewModel.tradeFees.vat} </div>
                                    </div>
                                    <div className='row'>
                                        <div className='col-8'>STRATE: </div>
                                        <div className='col-4' style={{textAlign: "right"}} hidden={!canContinue}>R {viewModel.tradeFees.strateFee} </div>
                                    </div>
                                    <div className='row'>
                                        <div className='col-8'>Total Fees: </div>
                                        <div className='col-4' style={{textAlign: "right"}} hidden={!canContinue}>R {viewModel.tradeFees.totalFees}</div>
                                    </div>
                                </div>

                                <hr/>

                                <div className='row' style={{paddingBottom: "Inherit"}}>
                                    <div className='col-8'>Final Amount: </div>
                                    <div className='col-4' style={{textAlign: "right"}} hidden={!canContinue}>R {viewModel.finalAmount} </div>
                                </div>

                                <div >
                                    <Neo.Button type='button' className="btn btn-info" style={{padding: "10px", width: "30%", textAlign: "right"}} disabled={!canContinue} onClick={() => viewModel.showBankDetails()}>Confirm</Neo.Button>
                                </div>
                            </Neo.Form>
                        </div>
                        <div className="col-2 col-md-4 text-right">
                            <div className="content-box" style={{fontSize: "larger", textAlign: "center"}}>
                                <label style={{fontSize: "small"}}>Available Holding</label>
                                <div style={{fontWeight: "bold"}}>R {viewModel.instrumentBalanceInfo?.valueAvailable ?? 0}</div>
                            </div>
                        </div>
                    </div>

                    
                </div>

                <Neo.Modal 
                title="Deposit Account Details" bindModel={viewModel.meta.bankDetailsModal}
                size="lg"
                closeButton={false}
                acceptButton={{ text: "Submit", onClick: () => this.bankDetailsConfirmed()}}>
                {() => (
                    <div>
                        <SimpleBankAccountDetails bankAccount={viewModel.bankDetails}/>
                        <div>
                            <div style={{paddingBottom: "5px"}}>
                                <ClickLink onClick={() => this.beginCancelWithdrawal()}>Edit Bank Details</ClickLink>
                            </div>
                        </div>
                    </div>
                )}  
                </Neo.Modal>

                <Neo.Modal 
                title="Enter your OTP"
                size="lg"
                show={viewModel.showOtpPanel} 
                onClose={() => viewModel.showOtpPanel = false}
                buttons={
                    [{
                        text: "Submit",
                        variant: "secondary",
                        icon: "check",
                        onClick: () => this.props.viewModel.setSaleInformation(otpEntered)
                    },
                    {
                        text: "Resend", 
                        variant: "primary", 
                        icon: "question",
                        onClick: () => this.close()
                    }]
                }>
                        
                </Neo.Modal>
                

            </div>
        );
    }
    
    private beginCancelWithdrawal() {
        this.props.viewModel.bankDetailsModal = false;
        ModalUtils.showYesNoDismissible(
            "Cancel Withdrawal", 
            "Please note that your new bank details needs to be verified before you can submit this withdrawal instruction. Please look out for the verification email from hub@etfsa.co.za.  Once received, please reload your withdrawal instruction.",
            () => this.props.viewModel.EditBankDetails());
    }

    // private withdrawAll() {
    //     if (this.props.viewModel.withdrawalAmount !== (this.props.viewModel.instrumentInfo.valueAvailable - this.props.viewModel.tradeFees.totalFees)) {
    //         this.props.viewModel.withdrawalAmount = this.props.viewModel.instrumentInfo.valueAvailable;
    //         this.props.viewModel.setTransactionFees();
    //     }
    //     this.props.viewModel.WithdrawAvailableUnits();
    // }

    private bankDetailsConfirmed(){
        this.props.viewModel.bankDetailsModal = false;
        ModalUtils.showYesNoDismissible(
            "You are selling your " + this.props.viewModel.instrumentBalanceInfo?.instrument, 
            "Are you sure you want to sell your ETF holdings? Your funds should clear in your bank account within 5 - 7 working days.",
            () => this.props.viewModel.SendOtp());
    }
}