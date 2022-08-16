import React from "react";
import ProductsVM from "./ProductsVM";
import { observer } from "mobx-react";
import { Neo } from "@singularsystems/neo-react";
import Funnel from "../../../assets/img/funnel.svg";
import ProductAccordion from "../Components/ProductAccordion";

interface IProductProps {
  viewModel: ProductsVM
}

@observer
export default class ProductComponent extends React.Component<IProductProps> {
  
  render() {
    const viewModel = this.props.viewModel;
    {/* TODO: 
      [ ] Align research link properly
      [ ] Add lable for instrument providers
      [ ] fix <select> dropdown button
      [ ] strategy name do not show on dropdown, fix this.
      [ ] onclick of the clear button on the instrument provider dropdown, it should empty the list and show the funnel
      [ ] onAccordionselect
      [ ] redirect to old site
    */ }

    return (
      <div className="page-container">
        <Neo.GridLayout alignItems="center">
          <Neo.AutoCompleteDropDown
            placeholder="Search for your product"
            bind={viewModel.searchParams.meta.instrumentID}
            displayMember="instrumentName"
            valueMember="instrumentID"
            onItemSelected={() => viewModel.onSeachInputSelect()}
            items={viewModel.readonlyInstruments}
          />
          
          {/* <Neo.Link
            onClick={() =>
              window.open(`${viewModel.researchPageUrl}`, "_blank")
            }
            >
            Research Page
          </Neo.Link> */}
        </Neo.GridLayout>
        <Neo.GridLayout md={4} className="filters-container">
          <Neo.FormGroup bind={viewModel.searchParams.meta.regionID} select={{ items: viewModel.regions, allowNulls: true,onItemSelected: () => viewModel.onFilterChange()}} />
          <Neo.FormGroup bind={viewModel.searchParams.meta.assetClassID} select={{ items: viewModel.assetClasses, allowNulls: true, onItemSelected: () => viewModel.onFilterChange()}} />
            <Neo.AutoCompleteDropDown 
              items={viewModel.instrumentProviders}
              bindItems={viewModel.searchParams.meta.instrumentProviders}
              onItemSelected={() => viewModel.onFilterChange()}
              name={"Instrument Providers"}
              hideSelectedOptions={true}
              
            />
          <Neo.FormGroup bind={viewModel.searchParams.meta.strategyID} select={{ items: viewModel.strategies, onItemSelected: () => viewModel.onFilterChange()}} />
        </Neo.GridLayout>
          <div className={ viewModel.filteredInstuments ? "product-list-container" : "no-instrument-container"}>
              { viewModel.filteredInstuments 
              ? viewModel.filteredInstuments.map((i) => (
                <ProductAccordion key={i.entityIdentifier} instrument={i} viewModel={viewModel}/>
              ))
              :
                <>
                  <img src={Funnel} alt="funnel" className="funnel" />
                  <p>Use the filters above to find products</p>
                </>
              }
              </div>
      </div>
    );
  }
}
