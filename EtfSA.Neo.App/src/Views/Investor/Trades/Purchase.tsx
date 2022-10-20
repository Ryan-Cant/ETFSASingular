import { EnumHelper, Misc, NumberUtils } from "@singularsystems/neo-core";
import { Neo, NeoGrid } from "@singularsystems/neo-react";
import { observer } from "mobx-react";
import React from "react";
import { TradeRequest } from "../../../Models/Base/TradeRequest";
import { InvestmentType } from "../../../Models/Registration/Enums/InvestmentType";
import { DebitOrderDates } from "../../../Models/Registration/Enums/DebitOrderDate";
import { PaymentType } from "../../../Models/Registration/Enums/PaymentType";
import TradeCostDetails from "../Components/TradeCostDetails";
import PurchaseVM from "./PurchaseVM";
import ClickLink from "../../../App/Components/ClickLink";
import TradeConfirmationComponent from "../../Registration/Components/TradeConfirmationComponent";

interface IPurchaseProps {
  viewModel: PurchaseVM;
}

EnumHelper.decorateEnum(PaymentType, (d) => {
  d.describe(PaymentType.EFT, "ETF");
  d.describe(PaymentType.OnceOffCollection, "Once Off Collection");
})

@observer
export default class PurchaseComponent extends React.Component<IPurchaseProps> {

  render() {
    const { viewModel } = this.props;
    const validation = viewModel.tradeRequest.validator.getRuleResult(TradeRequest.validTradeRules);

    return (
      <div className="transaction-page">
        <div className="page-container">
          <div className="row">
            <div className="col-md-9">
              <div className="row">
                <div
                  className="fieldset-content-box ml-3 col-5"
                  key={viewModel.tradeRequest.meta.investmentTypeID.uniqueID}
                >
                <label>{"Investment Type"}</label>
                  <fieldset>
                    <Neo.RadioList
                      bind={viewModel.tradeRequest.meta.investmentTypeID}
                      radioList={{ enumType: InvestmentType }}
                    />
                  </fieldset>
                </div>
                <div
                  className="fieldset-content-box ml-4 col-5"
                  key={viewModel.tradeRequest.meta.paymentMethodID.uniqueID}
                >
                  <label>{viewModel.tradeRequest.investmentTypeID === InvestmentType.OnceOffInvestment ? "Payment Type" : "Debit Order Date"}</label>
                  <fieldset>
                    {viewModel.tradeRequest.investmentTypeID === InvestmentType.OnceOffInvestment ? (
                      <Neo.RadioList
                        bind={viewModel.tradeRequest.meta.paymentMethodID}
                        radioList={{ enumType: PaymentType }}
                      />
                    ) : (
                      <Neo.RadioList
                        bind={viewModel.tradeRequest.meta.debitOrderDate}
                        radioList={{ enumType: DebitOrderDates }}
                      />
                    )}
                  </fieldset>
                </div>
              </div>
              <hr />
              <div className="row">
                <Neo.Form
                  model={viewModel.tradeRequest}
                  onSubmit={() => viewModel.beginTradeConfirmation()}
                  className="col-12"
                >
                   <div>
                   <NeoGrid.Grid
                      items={viewModel.tradeRequest.selectedInstruments}
                      addButton={{
                        text: "Add Instrument", variant: "info"
                      }}
                      className="mb-1"
                    >
                      {(item, meta) => (
                        <NeoGrid.Row>
                          <NeoGrid.Column
                            bindContext={item.meta.instrumentID}
                            className="column-width-30"
                            label={"Instrument"}
                            alignment={"left"}
                          >
                            <Neo.AutoCompleteDropDown
                              items={viewModel.availableInstruments}
                              bind={item.meta.instrumentID}
                              bindDisplay={item.meta.instrument}
                              displayMember="instrumentName"
                              valueMember="instrumentID"
                            />
                          </NeoGrid.Column>
                          <NeoGrid.Column
                            bind={meta.amount}
                            numProps={{
                              format: Misc.NumberFormat.CurrencyDecimals,
                              currencySymbol: "R",
                            }}
                            width={"20%"}
                            label="Amount"
                            disabled={item.instrumentID === null}
                            onChange={() => viewModel.calculateTradeFees()}
                          />
                          <NeoGrid.Column
                            display={meta.estimatedUnits}
                            numProps={{ format: Misc.NumberFormat.CurrencyDecimals, currencySymbol: "R" }}
                            width={"15%"}
                            label="Est. Units" />
                          <NeoGrid.ButtonColumn
                            showDelete
                            onClick={() => viewModel.tradeRequest.initSelectedInstrumentsDropdown()}
                            buttonSize="sm"
                          />
                        </NeoGrid.Row>
     
                      )}
                    </NeoGrid.Grid> 
                  </div>
                  <div className="mb-3 ml-4">
                  {viewModel.tradeRequest.investmentTypeID === InvestmentType.RecurringInvestment && viewModel.recurringTradeRequest &&
                      <div className="row">
                        <div className="content-box col-md-11 ml-4 mb-3 mt-2">
                          <label>You have existing recurring investments, this instruction will be added to that list. Click <ClickLink onClick={() => viewModel.showAccountInformationPanel()}>here</ClickLink> to manage your existing recurring trade requests</label>
                        </div>
                      </div>
                    }
                    <div hidden={!viewModel.hasTradeCosts}>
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
                      tooltip={validation?.getDisplayInfo(true).displayText}
                    >
                      Confirm
                    </Neo.Button>
                  </div>
                </Neo.Form>
              </div>
            </div>
            <div className="col-md-3 mb-3">
                <div className="content-box">
                  <label>Total Purchase Amount</label>
                  <div>{NumberUtils.format(viewModel.tradeRequest.totalPurchaseAmount, Misc.NumberFormat.CurrencyDecimals, "R")}</div>
                </div>
            </div>
          </div>
        </div>
        <TradeConfirmationComponent viewModel={viewModel} tradeConfirmationVM={viewModel.tradeConfirmation}/>
      </div>
    );
  }
}
