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
            bind={viewModel.filterCriteria.meta.instrumentID}
            displayMember="instrumentName"
            valueMember="instrumentID"
            items={viewModel.readonlyInstruments}
          />
          {viewModel.filterCriteria.isSelfDirty && <img className="clear-filters" src={closeIcon} alt={"clear filters"} onClick={() => viewModel.clearFilterCriteria()} />}
        </div>
        <Neo.GridLayout md={4} className="filters-container" alignItems="center">
          <Neo.FormGroup bind={viewModel.filterCriteria.meta.regionID} select={{ items: viewModel.regions, allowNulls: true, nullText: "Choose the region", onItemSelected: () => viewModel.onItemSelect()}} />
          <Neo.FormGroup bind={viewModel.filterCriteria.meta.assetClassID} select={{ items: viewModel.assetClasses, allowNulls: true, nullText: "Choose the asset class", onItemSelected: () => viewModel.onItemSelect()}} />
          <Neo.FormGroup bindContext={viewModel.filterCriteria.meta.instrumentProviderIDs} select={{items: viewModel.instrumentProviders}} placeholder="Choose the provider">
          <Neo.AutoCompleteDropDown
            items={viewModel.instrumentProviders}
            bindItems={viewModel.filterCriteria.meta.instrumentProviders}
            onItemSelected={()=> viewModel.onItemSelect()}
            placeholder="Choose the provider"
          />
          </Neo.FormGroup>
          <Neo.FormGroup bind={viewModel.filterCriteria.meta.strategyID} select={{ items: viewModel.strategies, allowNulls: true, nullText: "Choose the provider", onItemSelected: () => viewModel.onItemSelect()}} />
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