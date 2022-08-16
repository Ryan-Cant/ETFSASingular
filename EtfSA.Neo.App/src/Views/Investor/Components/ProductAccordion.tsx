import { Neo } from "@singularsystems/neo-react";
import { Console } from "console";
import { observer } from "mobx-react";
import React, { Component } from "react";
import Instrument from "../../../Models/Base/Instrument";
import ProductsVM from "../Trades/ProductsVM";

interface IProductAccordionProps {
  instrument: Instrument;
  viewModel: ProductsVM;
}

@observer
export default class ProductAccordion extends Component<IProductAccordionProps> {

  render() {
    const { instrument, viewModel } = this.props;
    return (
      <div className="product-container" >
        <span className="logo-container">
          <img
            src={viewModel.documentApiClient.getInstrumentProviderImageUrl(
              instrument.instrumentProviderID
            )}
            alt="logo"
          />
        </span>
        <span className="rating">{instrument.totalExpenseRatio}%</span>
        <div className="information-wrapper">
          <p className="title" onClick={() => instrument.isExpanded = !instrument.isExpanded}>
            {instrument.instrumentName}
          </p>
          <p hidden={!instrument.isExpanded}>{instrument.instrumentDescription}</p>
          <p className="instrumentCode">{instrument.instrumentCode}</p>
          <div className="extra-info-wrapper" hidden={!instrument.meta.isExpanded}>
            <p>
              <b>Type:</b> {instrument.investableType}
            </p>
            <p>
              <b>ISIN:</b> {instrument.isin}
            </p>
            <p>
              <b>Income Treatment:</b> {instrument.incomeTreatmentDescription}
            </p>
          </div>
          <Neo.Button className="button-invest" onClick={() => {}}>
            Invest
          </Neo.Button>
          {/*  should navigate to the invest page with the correct instrument*/}
        </div>
      </div>
    );
  }
}
