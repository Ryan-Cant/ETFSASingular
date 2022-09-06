import React from "react";
import ProductsVM from "./ProductsVM";
import { observer } from "mobx-react";
import { Neo } from "@singularsystems/neo-react";
import Funnel from "../../../assets/img/funnel.svg";
import ProductAccordion from "../Components/ProductAccordion";
import closeIcon from '../../../assets/img/close-icon.svg';

interface IProductProps {
  viewModel: ProductsVM
}

@observer
export default class ProductComponent extends React.Component<IProductProps> {
  
  render() {
    const viewModel = this.props.viewModel;

    return (
      <div className="page-container">
        <div>
          <Neo.AutoCompleteDropDown
            className="col-md-6"
            placeholder="Search for your product"
            bind={viewModel.searchParams.meta.instrumentID}
            displayMember="instrumentName"
            valueMember="instrumentID"
            items={viewModel.readonlyInstruments}
          />
          {viewModel.searchParams.isSelfDirty && <img className="clear-filters" src={closeIcon} alt={"clear filters"} onClick={() => viewModel.clearFilters()} />}
        </div>
        <Neo.GridLayout md={4} className="filters-container" alignItems="center">
          <Neo.FormGroup bind={viewModel.searchParams.meta.regionID} select={{ items: viewModel.regions, allowNulls: true, nullText: "Choose the region", onItemSelected: () => viewModel.searchParams.instrumentID = null}} />
          <Neo.FormGroup bind={viewModel.searchParams.meta.assetClassID} select={{ items: viewModel.assetClasses, allowNulls: true, nullText: "Choose the asset class", onItemSelected: () => viewModel.searchParams.instrumentID = null}} />
          <div className="form-group">
            <label htmlFor={viewModel.searchParams.meta.instrumentProviders.uniqueID}>Instrument Provider</label>
            <Neo.AutoCompleteDropDown
              id={viewModel.searchParams.meta.instrumentProviders.uniqueID}
              items={viewModel.instrumentProviders}
              bindItems={viewModel.searchParams.meta.instrumentProviders}
              onItemSelected={() => viewModel.searchParams.instrumentID = null}
              placeholder="Choose the provider"
            />
          </div>
          <Neo.FormGroup bind={viewModel.searchParams.meta.strategyID} select={{ items: viewModel.strategies, allowNulls: true, nullText: "Choose the provider", onItemSelected: () => viewModel.searchParams.instrumentID = null}} />
        </Neo.GridLayout>
        <div className={ viewModel.filteredList.length > 0 ? "product-list-container" : "empty-product-list-container"}>
            { viewModel.filteredList.length > 0 
            ? viewModel.filteredList.map(i => <ProductAccordion key={i.entityIdentifier} instrument={i} viewModel={viewModel}/>)
            : <>
                <img src={Funnel} alt="funnel" className="funnel" />
                <p>Use the filters above to find products</p>
              </>
            }
        </div>
      </div>
    )
  }
}