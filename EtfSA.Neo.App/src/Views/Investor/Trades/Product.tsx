import React from "react";
import ProductsVM from "./ProductsVM";
import { observer } from "mobx-react";
import { Neo, NeoGrid } from "@singularsystems/neo-react";

interface IProductProps {
  viewModel: ProductsVM;
  portfolioTypeId: number;
}

@observer
export default class ProductComponent extends React.Component<IProductProps> {
  showHideDescription = (state: boolean) => {};

  render() {
    const viewModel = this.props.viewModel;
    let isExpanded = false;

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
          <NeoGrid.Grid items={viewModel.instruments} className="mb-1">
             {(item, meta) => (
              <div className="product">
                <span className="logo-wrapper">
                  {viewModel.documentApiClient.getInstrumentProviderImageUrl(
                    item.instrumentProviderID!
                  )}
                </span>
                <span className="rating">{item.meta.totalExpenseRatio}%</span>
                <div className="information-wrapper">
                  <p className="title" onClick={() => this.showHideDescription(false)}>{item.meta.instrumentName}</p>
                  <p className="description" hidden={isExpanded}>{item.meta.instrumentDescription}</p>
                  <p className="instrumentCode">{item.meta.instrumentCode}</p>
                  <div className="extra-info-wrapper" hidden={isExpanded}>
                    <p><b>Type:</b> {item.meta.investableType}</p>
                    <p><b>ISIN:</b> {item.meta.isin}</p>
                    <p><b>Income Treatment:</b> {item.meta.incomeTreatmentDescription}</p>
                  </div>
                  <Neo.Button className="button-invest" disabled={true} onClick={() => {}} />
                  {/*  should navigate to the invest page with the correct */}
                </div>
              </div>
            )} 
          </NeoGrid.Grid>
        </Neo.Form>
      </div>
    );
  }
}
