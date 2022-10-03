import React from "react";
import ProductsVM, { ProductViewType } from "./ProductsVM";
import { observer } from "mobx-react";
import { Neo, Views } from "@singularsystems/neo-react";
import Funnel from "../../../assets/img/funnel.svg";
import ProductAccordion from "../Components/ProductAccordion";
import closeIcon from "../../../assets/img/close-icon.svg";
import BreadCrumb from "../../../App/Components/BreadCrumb";
import { BreadCrumbItem } from "@singularsystems/neo-react/dist/Routing";
import { Link } from "react-router-dom";
import { EnumHelper } from "@singularsystems/neo-core";
import Purchase from "./Purchase";

class ProductParams {
  viewType = {};
  // instrumentCode = {};
}

@observer
export default class ProductView extends Views.ViewBase<
  ProductsVM,
  ProductParams
> {
  static params = new ProductParams();
  
  constructor(props: unknown) {
    super("Products", ProductsVM, props);
  }

  // viewParamsUpdated() {
  //   this.viewModel.viewType = this.viewParams.viewType.value as ProductViewType;
  //   this.viewParams.viewType.description = this.viewModel.viewType ? EnumHelper.getItemMetadata(ProductViewType, this.viewModel.viewType).display : "";

  //   if (this.viewParams.viewType.value === ProductViewType.Buys && this.viewParams.instrumentCode !== null) {
  //       this.viewModel.beginBuy(this.viewParams.instrumentCode.asString());
  //   }
  // }

  public getBreadCrumbList(): BreadCrumbItem[] {
    const breadcrumbList = super.getBreadCrumbList();

    breadcrumbList.splice(0, 0, {
      label:
        this.viewModel.investorService.investorData?.selectedPortfolio
          ?.portfolioType!,
    });

    return breadcrumbList;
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

        <div className="title">
          {viewModel.viewType === ProductViewType.Buys
            ? "Investment Instruction:"
            : "Products"}
        </div>
        <div className="components-container">
          {viewModel.viewType !== ProductViewType.Buys ? (
            <div className="filters">
              <div>
                <Neo.AutoCompleteDropDown
                  className="col-md-6"
                  placeholder="Search for your product"
                  bind={viewModel.filterCriteria.meta.instrumentID}
                  displayMember="instrumentName"
                  valueMember="instrumentID"
                  items={viewModel.readonlyInstruments}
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
              <div
                className={`product-list ${
                  viewModel.filteredList.length === 0 ? "no-results" : ""
                }`}
              >
                {viewModel.filteredList.length > 0 ? (
                  viewModel.filteredList.map((i) => (
                    <ProductAccordion
                      key={i.entityIdentifier}
                      instrument={i}
                      viewModel={viewModel}
                      onSelect={(code) => {
                        this.viewParams.setValues({viewType: ProductViewType.Buys})
                        this.viewModel.beginBuy(code);
                      }}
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
          ) : (
            <Purchase viewModel={viewModel.purchaseVM!}/>
          )}
        </div>
      </div>
    );
  }
}
