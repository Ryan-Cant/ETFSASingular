import React from "react";
import ProductsVM from "./ProductsVM";
import { observer } from "mobx-react";
import { Neo } from "@singularsystems/neo-react";
import Instrument from "../../../Models/Base/Instrument";

interface IProductProps {
  viewModel: ProductsVM;
  portfolioTypeId: number;
}

@observer
export default class ProductComponent extends React.Component<IProductProps> {

  showHideDescription = (instrument: Instrument) => {
    instrument.isExpanded = !instrument.isExpanded
  };

  render() {
    const viewModel = this.props.viewModel;

    return (
      <div className="page-container">
        <Neo.Form model={viewModel.instrument}>
            <Neo.AutoCompleteDropDown
              bind={viewModel.instrument.meta.instrumentID}
              displayMember="instrumentName"
              valueMember="instrumentID"
              onItemSelected={() => {}}
              items={viewModel.instruments}
            />
          <Neo.Link
            onClick={() =>
              window.open(`${viewModel.researchPageUrl}`, "_blank")
            }
          >
            Research Page
          </Neo.Link>
          <div className="product-list-container">
            {viewModel.instruments !== null && viewModel.instruments.map(i => 
              <div className="product-container" key={i.entityIdentifier}>
                <span className="logo-container">
                  <img src={viewModel.documentApiClient.getInstrumentProviderImageUrl(i.instrumentProviderID)} alt="logo" />
                </span>
                <span className="rating">{i.totalExpenseRatio}%</span>
                <div className="information-wrapper">
                  <p className="title" onClick={() => this.showHideDescription(i)}>{i.instrumentName}</p>
                  <Neo.Column bind={i.meta.isExpanded} label="description" hidden={!i.isExpanded}>{i.instrumentDescription}</Neo.Column>
                  <p className="instrumentCode">{i.instrumentCode}</p>
                  <div className="extra-info-wrapper" hidden={!i.isExpanded}>
                    <p><b>Type:</b> {i.investableType}</p>
                    <p><b>ISIN:</b> {i.isin}</p>
                    <p><b>Income Treatment:</b> {i.incomeTreatmentDescription}</p>
                  </div>
                  <Neo.Button className="button-invest" onClick={() => {}}>Invest</Neo.Button>
                  {/*  should navigate to the invest page with the correct instrument*/}
                </div>
              </div>
              )}
          </div>
        </Neo.Form>
      </div>
    );
  }
}
