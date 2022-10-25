import React from "react";
import { Neo, Views } from "@singularsystems/neo-react";
import { BreadCrumbItem } from "@singularsystems/neo-react/dist/Routing";
import ProductsVM from "./ProductsVM";
import { observer } from "mobx-react";
import Funnel from "../../../assets/img/funnel.svg";
import ProductAccordion from "../Components/ProductAccordion";
import closeIcon from "../../../assets/img/close-icon.svg";
import BreadCrumb from "../../../App/Components/BreadCrumb";
import { Link } from "react-router-dom";
import PurchaseView from "./Purchase";

@observer
export default class ProductView extends Views.ViewBase<ProductsVM> {
  
  constructor(props: unknown) {
    super("Products", ProductsVM, props);
  }

  public getBreadCrumbList(): BreadCrumbItem[] {
        return super.getBreadCrumbList();
  }

  render() {
    const viewModel = this.viewModel;

    return (
      <div className="product-container">
        <div className="header">
          <BreadCrumb rootItem={{ label: "Home", link: "/" }} />
          <Link
            to={{ pathname: viewModel.researchPageUrl }}
            className="btn btn-primary"
            target="_blank"
          >
            Research Page
          </Link>
        </div>

        <div className="title">Products</div>
        <div className="components-container">
            <div className="filters">
              <div>
                <Neo.AutoCompleteDropDown
                  className="col-md-6"
                  placeholder="Search for your product"
                  bind={viewModel.filterCriteria.meta.instrumentID}
                  displayMember="instrumentName"
                  valueMember="instrumentID"
                  items={viewModel.instruments}
                />
                {viewModel.filterCriteria.isSelfDirty && (
                  <img
                    className="clear-filters"
                    src={closeIcon}
                    alt={"clear filters"}
                    onClick={() => viewModel.clearFilterCriteria()}
                  />
                )}
              </div>
              <Neo.GridLayout md={4}>
                <Neo.FormGroup
                  bind={viewModel.filterCriteria.meta.regionID}
                  select={{
                    items: viewModel.appDataCache.regions.fetchInitial(),
                    allowNulls: true,
                    nullText: "Choose the region",
                    onItemSelected: () => viewModel.onItemSelect(),
                  }}
                />
                <Neo.FormGroup
                  bind={viewModel.filterCriteria.meta.assetClassID}
                  select={{
                    items: viewModel.appDataCache.assetClasses.fetchInitial(),
                    allowNulls: true,
                    nullText: "Choose the asset class",
                    onItemSelected: () => viewModel.onItemSelect(),
                  }}
                />
                <Neo.FormGroup
                  bindContext={
                    viewModel.filterCriteria.meta.instrumentProviderIDs
                  }
                  select={{
                    items: viewModel.appDataCache.providers.fetchInitial(),
                  }}
                >
                  <Neo.AutoCompleteDropDown
                    items={viewModel.appDataCache.providers.fetchInitial()}
                    bindItems={
                      viewModel.filterCriteria.meta.instrumentProviders
                    }
                    onItemSelected={() => viewModel.onItemSelect()}
                    placeholder="Choose the provider"
                  />
                </Neo.FormGroup>
                <Neo.FormGroup
                  bind={viewModel.filterCriteria.meta.strategyID}
                  select={{
                    items: viewModel.appDataCache.strategies.fetchInitial(),
                    allowNulls: true,
                    nullText: "Choose the Strategy",
                    onItemSelected: () => viewModel.onItemSelect(),
                  }}
                />
              </Neo.GridLayout>
              <div className={`product-list ${viewModel.filteredList.length === 0 ? "no-results" : ""}`}>
                {viewModel.filteredList.length > 0 ? (
                  viewModel.filteredList.map((i) => (
                    <ProductAccordion
                      key={i.entityIdentifier}
                      instrument={i}
                      viewModel={viewModel}
                      onSelect={ic => this.navigation.navigateToView(PurchaseView, { instrumentCode: ic })}
                    />
                  ))
                ) : (
                  <>
                    <img src={Funnel} alt="funnel" className="funnel" />
                    <p>Use the filters above to find products</p>
                  </>
                )}
              </div>
            </div>
        </div>
      </div>
    );
  }
}