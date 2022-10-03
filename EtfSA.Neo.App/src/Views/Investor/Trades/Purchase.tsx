import { Misc, NumberUtils } from "@singularsystems/neo-core";
import { Neo, NeoGrid } from "@singularsystems/neo-react";
import { observer } from "mobx-react";
import React from "react";
import { Purchase } from "../../../Models/Base/TradeRequest";
import { ContributionType } from "../../../Models/Registration/Enums/ContributionType";
import { DebitOrderDates } from "../../../Models/Registration/Enums/DebitOrderDate";
import { PaymentType } from "../../../Models/Registration/Enums/PaymentType";
import TradeCostDetails from "../Components/TradeCostDetails";
import PurchaseVM from "./PurchaseVM";

interface IPurchaseProps {
  viewModel: PurchaseVM;
}

@observer
export default class PurchaseComponent extends React.Component<IPurchaseProps> {
  render() {
    let { viewModel } = this.props;
    const validation = viewModel.purchase.validator.getRuleResult(Purchase.validTradeRules);

    return (
      <div className="product-container">
        <div className="page-container">
          <div className="row justify-content-between">
            <div className="col-md-9">
              <div className="row">
                <div
                  className="content-box ml-3"
                  key={viewModel.purchase.meta.contributionType.uniqueID}
                >
                  <div className="header">
                    <label>{"Contribution Type"}</label>
                  </div>
                  <fieldset>
                    <Neo.RadioList
                      bind={viewModel.purchase.meta.contributionType}
                      radioList={{ enumType: ContributionType }}
                    />
                  </fieldset>
                </div>
                <div
                  className="content-box ml-4"
                  key={viewModel.purchase.meta.paymentType.uniqueID}
                >
                  <div className="header">
                    <label>
                      {viewModel.purchase.contributionType ===
                      ContributionType.OnceOffInvestment
                        ? "Payment Type"
                        : "Debit Order Date"}
                    </label>
                  </div>
                  <fieldset>
                    {viewModel.purchase.contributionType ===
                    ContributionType.OnceOffInvestment ? (
                      <Neo.RadioList
                        bind={viewModel.purchase.meta.paymentType}
                        radioList={{ enumType: PaymentType }}
                      />
                    ) : (
                      <Neo.RadioList
                        bind={viewModel.purchase.meta.debitOrderDate}
                        radioList={{ enumType: DebitOrderDates }}
                      />
                    )}
                  </fieldset>
                </div>
              </div>
              <hr />
              <div className="row">
                <Neo.Form
                  model={viewModel.purchase}
                  onSubmit={() => viewModel.showOtp()}
                  className="col-12"
                >
                  <div>
                    <NeoGrid.Grid
                      items={viewModel.purchase.selectedInstruments}
                      addButton={{
                        text: "Add Instrument",
                      }}
                      className="mb-1"
                    >
                      {(item, meta) => (
                        <NeoGrid.Row>
                          <NeoGrid.Column
                            bindContext={item.meta.instrumentID_To}
                            className="column-width-30"
                            label={"Instrument"}
                            alignment={"left"}
                          >
                            <Neo.AutoCompleteDropDown
                              items={viewModel.availableInstruments}
                              bind={item.meta.instrumentID_To}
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
                            disabled={item.instrumentID_To === 0}
                            onChange={() => viewModel.purchase.calcTradeFees()}
                          />
                          <NeoGrid.ButtonColumn
                            showDelete
                            onClick={() => viewModel.purchase.selectedInstruments.length === 0 && viewModel.purchase.selectedInstruments.addNew() }
                            buttonSize="sm"
                          />
                        </NeoGrid.Row>
                      )}
                    </NeoGrid.Grid>
                  </div>
                  <div className="text-right">
                    <Neo.Button
                      variant="primary"
                      isSubmit
                      disabled={!viewModel.purchase.isValid}
                      tooltip={validation?.getDisplayInfo(true).displayText}
                    >
                      Confirm
                    </Neo.Button>
                  </div>
                </Neo.Form>
              </div>
              <div className="row ml-2">
                <TradeCostDetails tradeFees={viewModel.purchase.tradeFees} />
              </div>
            </div>
            <div className="col-md-3 mb-3">
              <div className="content-box">
                <label>Total Purchase Amount</label>
                <hr />
                {NumberUtils.format(viewModel.purchase.totalPurchaseAmount, Misc.NumberFormat.CurrencyDecimals, "R")}
              </div>
            </div>
          </div>
        </div>
      </div>
    );
  }
}
