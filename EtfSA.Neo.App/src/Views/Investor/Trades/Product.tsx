import React from "react";
import ProductsVM, { SearchParams } from "./ProductsVM";
import { observer } from "mobx-react";
import { Neo } from "@singularsystems/neo-react";
import Instrument from "../../../Models/Base/Instrument";


interface IProductProps {
  viewModel: ProductsVM
}

@observer
export default class ProductComponent extends React.Component<IProductProps> {

  showHideDescription = (instrument: Instrument) => {
    instrument.isExpanded = !instrument.isExpanded;
  };

  render() {
    const viewModel = this.props.viewModel;

    return (
      <div className="page-container">
        <div>
          <Neo.GridLayout alignItems="center" className="search-input-container">
            <Neo.AutoCompleteDropDown
              bind={viewModel.searchParams.meta.instrumentID}
              displayMember="instrumentName"
              valueMember="instrumentID"
              onItemSelected={() => viewModel.onItemChange()}
              items={viewModel.readonlyInstruments}
            />
            <Neo.Link
              onClick={() =>
                window.open(`${viewModel.researchPageUrl}`, "_blank")
              }
              >
              Research Page
            </Neo.Link>
          </Neo.GridLayout>
              <Neo.GridLayout md={4}>
                <Neo.FormGroup bind={viewModel.searchParams.meta.regionID}  select={{ items: viewModel.regions, onItemSelected: () => viewModel.onItemChange()}} />
                <Neo.FormGroup bind={viewModel.searchParams.meta.assetClassID}  select={{ items: viewModel.assetClasses, onItemSelected: () => viewModel.onItemChange()}} />
                <Neo.FormGroup bind={viewModel.searchParams.meta.instrumentProviderID}  select={{ items: viewModel.instrumentProviders, onItemSelected: () => viewModel.onItemChange()}} />
                <Neo.FormGroup bind={viewModel.searchParams.meta.strategyID}  select={{ items: viewModel.strategies, onItemSelected: () => viewModel.onItemChange()}} />
              </Neo.GridLayout>
          <div className="product-list-container">
            {viewModel.filteredInstuments !== null &&
              viewModel.filteredInstuments.map((i) => (
                <div className="product-container" key={i.entityIdentifier}>
                  <span className="logo-container">
                    <img
                      src={viewModel.documentApiClient.getInstrumentProviderImageUrl(
                        i.instrumentProviderID
                      )}
                      alt="logo"
                    />
                  </span>
                  <span className="rating">{i.totalExpenseRatio}%</span>
                  <div className="information-wrapper">
                    <p
                      className="title"
                      onClick={() => this.showHideDescription(i)}
                    >
                      {i.instrumentName}
                    </p>
                    <p hidden={!i.isExpanded}>{i.instrumentDescription}</p>
                    <p className="instrumentCode">{i.instrumentCode}</p>
                    <div className="extra-info-wrapper" hidden={!i.isExpanded}>
                      <p>
                        <b>Type:</b> {i.investableType}
                      </p>
                      <p>
                        <b>ISIN:</b> {i.isin}
                      </p>
                      <p>
                        <b>Income Treatment:</b> {i.incomeTreatmentDescription}
                      </p>
                    </div>
                    <Neo.Button className="button-invest" onClick={() => {}}>
                      Invest
                    </Neo.Button>
                    {/*  should navigate to the invest page with the correct instrument*/}
                  </div>
                </div>
              ))}
          </div>
        </div>
      </div>
    );
  }
}
