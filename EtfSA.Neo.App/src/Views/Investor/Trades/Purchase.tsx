import { EnumHelper, Misc, NumberUtils } from "@singularsystems/neo-core";
import { Neo, NeoGrid, Routing, Views } from "@singularsystems/neo-react";
import { observer } from "mobx-react";
import React from "react";
import { TradeRequest } from "../../../Models/Base/TradeRequest";
import { InvestmentType } from "../../../Models/Registration/Enums/InvestmentType";
import { PaymentType } from "../../../Models/Registration/Enums/PaymentType";
import TradeCostDetails from "../Components/TradeCostDetails";
import PurchaseVM from "./PurchaseVM";
import ClickLink from "../../../App/Components/ClickLink";
import TradeConfirmationComponent from "../../Registration/Components/TradeConfirmationComponent";
import BreadCrumb from "../../../App/Components/BreadCrumb";
import { ValidationDisplayMode } from "@singularsystems/neo-core/dist/Validation/Misc";

class PurchaseParams {
    instrumentCode = {};
}

EnumHelper.decorateEnum(PaymentType, (d) => {
    d.describe(PaymentType.EFT, "EFT");
    d.describe(PaymentType.OnceOffCollection, "Once Off Collection");
});

@observer
export default class PurchaseView extends Views.ViewBase<PurchaseVM, PurchaseParams> {
    static params = new PurchaseParams();

    constructor(props: any) {
        super("Buys", PurchaseVM, props);
    }

    // async componentDidMount() {
    //     console.log(this.viewParams.instrumentCode.value, 'HERE');
    //     await this.viewModel.load(this.viewParams.instrumentCode.value === null ? "" : this.viewParams.instrumentCode.asString());
    // }

    async beforeRouteChanged(props: Routing.IRouteChangedProps) {
        // if (props.isNewView) {
        //     if (this.viewModel.validTradeRequest) {
        //         this.viewModel.updateCart();
        //     } else {
        //         props.leavePrompt = "Please fix the issues on the before leaving, if you leave now the information won't be saved."
        //     }
        // }

    }

    public getBreadCrumbList() {
        const breadcrumbs = super.getBreadCrumbList();

        breadcrumbs.splice(0, 0, {
            label: 'Product',
            link: '/product'
        });

        return breadcrumbs;
    }

    protected async viewParamsUpdated() {
        await this.viewModel.load(this.viewParams.instrumentCode.asString() === "none" ? "" : this.viewParams.instrumentCode.asString());
    }

    render() {
        const viewModel = this.viewModel;
        const validation = viewModel.tradeRequest.validator.getRuleResult(TradeRequest.validTradeRules);
        const debitOrderDays = viewModel.appDataCache.debitOrderDays.currentData;

        return (
            <div className="transaction-page">
                <BreadCrumb rootItem={{ label: "Home", link: "/" }} />
                <div className="search row">
                    <div className="title col-10">You are investing in:</div>
                    <div className="col-2">
                        <Neo.Button variant="info" className="mr-2" tooltip={"Go to search"} onClick={() => viewModel.navigateToDashboard(false)}>
                            <div className="icon-btn">
                                <span>Search</span>
                                <i className="fa fa-search-plus" />
                            </div>
                        </Neo.Button>
                    </div>
                </div>
                <div className="page-container">
                    <div className="row">
                        <div className="col-md-9">

                            <Neo.Form model={viewModel.tradeRequest} onSubmit={() => viewModel.beginTradeConfirmation()} validationDisplayMode={ValidationDisplayMode.Always}>

                                {/*Doug: I moved the below into the form to be able to use the validationDisplayMode={ValidationDisplayMode.Always} */}

                                <div className="row">
                                    <div className="fieldset-content-box ml-3 col-3" key={viewModel.tradeRequest.meta.investmentTypeID.uniqueID}>
                                        <label>{"Investment Type"}</label>
                                        <fieldset>
                                            <Neo.RadioList
                                                key={viewModel.tradeRequest.meta.investmentTypeID.uniqueID}
                                                bind={viewModel.tradeRequest.meta.investmentTypeID}
                                                radioList={{ enumType: InvestmentType }}
                                            />
                                        </fieldset>
                                    </div>
                                    <div className="fieldset-content-box ml-4 col-3">
                                        <label>{viewModel.tradeRequest.investmentTypeID === InvestmentType.OnceOffInvestment ? "Payment Type" : "Debit Order Date"}</label>
                                        {viewModel.tradeRequest.investmentTypeID === InvestmentType.OnceOffInvestment
                                            ?
                                            <fieldset>
                                                <Neo.RadioList
                                                    key={viewModel.tradeRequest.meta.paymentMethodID.uniqueID}
                                                    bind={viewModel.tradeRequest.meta.paymentMethodID}
                                                    radioList={{ enumType: PaymentType }}
                                                />
                                            </fieldset>
                                            :
                                            <fieldset>
                                                {/* I would love this debitOrderDay to have a default value (like 3rd day), but I've not looked into it */}
                                                <Neo.RadioList
                                                    key={viewModel.tradeRequest.meta.debitOrderDay.uniqueID}
                                                    bind={viewModel.tradeRequest.meta.debitOrderDay}
                                                    radioList={{ items: debitOrderDays, valueMember: "dayOfMonth", displayMember: "description" }}
                                                    //Doug: not working as intended, was last busy with this
                                                    onSelectCapture={() => viewModel.updateCart()}
                                                // Doug: worried about this, I didnt want to add it here and in the setSourceOfFundsValues, but this is done because these 2 can be null and fail validation
                                                // and because when a user comes back to the purchase page when already have cart items if they change the above it will not actually update until the change the instrument or amount
                                                // I added a "redundant" save method when exiting the page just to be sure, when doing that I don't really need the update cart here
                                                />
                                            </fieldset>
                                        }
                                    </div>
                                    <div className="fieldset-content-box ml-3 col-5" key={viewModel.tradeRequest.meta.sourceOfFundsID.uniqueID}>
                                        <label>{"Source of Funds"}</label>
                                        <fieldset>

                                            {/* Doug: this property is a bit bugged, when going to a user with no existing recurring trades and switching to recurring trades this property will be set to the first option, but is actually NULL.
                                                This is failing the cart save because the valid check is failing without letting the user know ( no red line over text box ) */}

                                            {/* I would say ignore the above comment, I can't seem to let it fail on me again. There was a particular scenario for it to fail, problem is when it does it removes 
                                            everything in the cart (I'll have to look into it when I'm back), maybe fixed */}

                                            {/* I've been testing using the 10@singular and 998@singular, 10@singular does have recurring trades on the descr side */}

                                            {/* Doug: Please leave comments if you see something out of place or want to offer advice */}
                                            <Neo.FormGroup bind={viewModel.tradeRequest.meta.sourceOfFundsID}
                                                select={{
                                                    items: viewModel.appDataCache.sourceOfFunds.currentData,
                                                    displayMember: "sourceOfFundsName",
                                                    onItemSelected: (i) => viewModel.setSourceOfFundsValues(i!)
                                                }} suppressLabel />
                                            <Neo.FormGroup bind={viewModel.tradeRequest.meta.sourceOfFundsAdditionalInfo} placeholder={viewModel.sourceOfFundPlaceholder} hidden={!viewModel.showFreeTextInput} label="Source of Funds additional info" />
                                        </fieldset>
                                    </div>
                                </div>
                                <hr />
                                <NeoGrid.Grid items={viewModel.tradeRequest.selectedInstruments} addButton={{ text: "Add Instrument", variant: "info" }} className="mb-1">
                                    {(item, meta) => (
                                        <NeoGrid.Row onBlur={async () => item.instrumentID !== 0 && item.amount > 0 ? await this.viewModel.updateCart() : ''}>
                                            <NeoGrid.Column bindContext={item.meta.instrumentID} className="column-width-30" label={"Instrument"} alignment={"left"}>
                                                <Neo.AutoCompleteDropDown
                                                    items={viewModel.availableInstruments}
                                                    bind={item.meta.instrumentID}
                                                    bindDisplay={item.meta.instrument}
                                                    displayMember="instrumentName"
                                                    onItemSelected={() => viewModel.calculateTradeFees()}
                                                    valueMember="instrumentID"
                                                />
                                            </NeoGrid.Column>
                                            <NeoGrid.Column
                                                bind={meta.amount} numProps={{ format: Misc.NumberFormat.CurrencyDecimals, currencySymbol: "R" }}
                                                width={"20%"}
                                                label="Amount"
                                                disabled={item.instrumentID === null}
                                                onChange={() => viewModel.calculateTradeFees()}
                                            />
                                            <NeoGrid.Column
                                                display={meta.estimatedUnits}
                                                width={"15%"}
                                                label="Est. Units"
                                                numProps={{ format: Misc.NumberFormat.NoDecimals, zeroText: "-" }}
                                            />
                                            <NeoGrid.ButtonColumn
                                                showDelete
                                                onClick={() => viewModel.deleteCartDetail(item.meta.instrumentID.value)}
                                                buttonSize="sm"
                                            />
                                        </NeoGrid.Row>
                                    )}
                                </NeoGrid.Grid>
                                <div className="mb-3 ml-4">
                                    {(viewModel.tradeRequest.investmentTypeID === InvestmentType.RecurringInvestment && viewModel.recurringTradeRequest) &&
                                        <div className="row">
                                            <div className="content-box col-md-11 ml-4 mb-3 mt-2">
                                                <label className="font-medium">You have existing recurring investments, this instruction will be added to that list. Click <ClickLink onClick={() => viewModel.showAccountInformationPanel()}>here</ClickLink> to manage your existing recurring trade requests</label>
                                            </div>
                                        </div>
                                    }
                                    <div hidden={!viewModel.tradeRequest.hasTradeCosts}>
                                        <h4>Total Costs for this Transaction</h4>
                                        <TradeCostDetails tradeFees={viewModel.tradeRequest.tradeFees} />
                                    </div>
                                    <hr />
                                    <div className="row" style={{ paddingBottom: "Inherit" }}>
                                        <div className="col-8">Estimated Final Amount:</div>
                                        <div className="col-4 text-right">{NumberUtils.format(viewModel.tradeRequest.estimatedFinalAmount, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                                    </div>
                                </div>
                                <div className="text-right">
                                    <Neo.Button
                                        variant="primary"
                                        isSubmit
                                        disabled={!viewModel.tradeRequest.isValid}
                                        tooltip={validation?.getDisplayInfo(true).displayText}>
                                        Confirm
                                    </Neo.Button>
                                </div>
                            </Neo.Form>
                        </div>
                        <div className="col-md-3 mb-3">
                            <div className="content-box">
                                <label>Total Purchase Amount</label>
                                <div>{NumberUtils.format(viewModel.tradeRequest.totalPurchaseAmount, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                            </div>
                        </div>
                    </div>
                </div>
                <TradeConfirmationComponent viewModel={viewModel} tradeConfirmationVM={viewModel.tradeConfirmation} />
            </div>
        );
    }
}
