import { Neo } from "@singularsystems/neo-react";
import React, { Component } from "react";
import ProductsVM from "../Trades/ProductsVM";
import Funnel from "../../../assets/img/funnel.svg";
import ProductAccordion from "../Components/ProductAccordion";
import closeIcon from "../../../assets/img/close-icon.svg";
import { Attributes, List, Model, ModelBase, NeoModel } from "@singularsystems/neo-core";
import Instrument from "../../../Models/Base/Instrument";

interface IProductList {
  viewModel: ProductsVM;
  onSelect(code: string): void;
}

@NeoModel
export class FilterCriteria extends ModelBase {

  public instrumentID: number | null = null

  @Attributes.Display("Region")
  public regionID: number | null = null

  @Attributes.Display("Asset Class")
  public assetClassID: number | null = null

  @Attributes.NoTracking()
  public instrumentProviders: Model.ISelectedItem[] = []
  
  @Attributes.Display("Provider")
  public instrumentProviderIDs: number[] = []

  @Attributes.Display("Strategy")
  public strategyID: number | null = null
}

export default class ProductListView extends Component<IProductList> {
  public filterCriteria = new FilterCriteria()

  render() {
    const { viewModel, onSelect } = this.props;

    return (
      <>
        <div className="title">Products</div>
        <div className="components-container">
          <div className="filters">
            <div>
              <Neo.AutoCompleteDropDown
                className="col-md-6"
                placeholder="Search for your product"
                bind={this.filterCriteria.meta.instrumentID}
                displayMember="instrumentName"
                valueMember="instrumentID"
                items={viewModel.readonlyInstruments}
              />
              {this.filterCriteria.isSelfDirty && (
                <img
                  className="clear-filters"
                  src={closeIcon}
                  alt={"clear filters"}
                  onClick={() => this.clearFilterCriteria()}
                />
              )}
            </div>
            <Neo.GridLayout md={4}>
              <Neo.FormGroup
                bind={this.filterCriteria.meta.regionID}
                select={{
                  items: viewModel.appDataCache.regions.fetchInitial(),
                  allowNulls: true,
                  nullText: "Choose the region",
                  onItemSelected: () => this.onItemSelect(),
                }}
              />
              <Neo.FormGroup
                bind={this.filterCriteria.meta.assetClassID}
                select={{
                  items: viewModel.appDataCache.assetClasses.fetchInitial(),
                  allowNulls: true,
                  nullText: "Choose the asset class",
                  onItemSelected: () => this.onItemSelect(),
                }}
              />
              <Neo.FormGroup
                bindContext={
                  this.filterCriteria.meta.instrumentProviderIDs
                }
                select={{
                  items: viewModel.appDataCache.providers.fetchInitial(),
                }}
              >
                <Neo.AutoCompleteDropDown
                  items={viewModel.appDataCache.providers.fetchInitial()}
                  bindItems={this.filterCriteria.meta.instrumentProviders}
                  onItemSelected={() => this.onItemSelect()}
                  placeholder="Choose the provider"
                />
              </Neo.FormGroup>
              <Neo.FormGroup
                bind={this.filterCriteria.meta.strategyID}
                select={{
                  items: viewModel.appDataCache.strategies.fetchInitial(),
                  allowNulls: true,
                  nullText: "Choose the Strategy",
                  onItemSelected: () => this.onItemSelect(),
                }}
              />
            </Neo.GridLayout>
          </div>
          <div
            className={`product-list ${
              this.filteredList.length === 0 ? "no-results" : ""
            }`}
          >
            {this.filteredList.length > 0 ? (
              this.filteredList.map((i) => (
                <ProductAccordion
                  key={i.entityIdentifier}
                  instrument={i}
                  viewModel={viewModel}
                  onSelect={() => onSelect(i.instrumentCode)}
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
      </>
    );
  }

  public get filteredList() {
    let searchListResult = Array.from(this.props.viewModel.readonlyInstruments)

    searchListResult = searchListResult.filter(i => 
      (!this.filterCriteria.instrumentID || (i.instrumentID === this.filterCriteria.instrumentID || this.filterCriteria.instrumentID === -1)) && 
      (!this.filterCriteria.regionID || i.regionID === this.filterCriteria.regionID) && 
      (!this.filterCriteria.assetClassID || i.assetClassID === this.filterCriteria.assetClassID) &&
      (!this.filterCriteria.strategyID || i.strategyID === this.filterCriteria.strategyID) &&
      (this.filterCriteria.instrumentProviders.length === 0 || this.filterCriteria.instrumentProviders.find(c => c.id === i.instrumentProviderID))
      )

    return this.filterCriteria.isSelfDirty ? searchListResult.filter(c => c.instrumentID !== -1) : [] 
  }

  public onItemSelect (test: boolean = false) {
    if (!test) {
      this.filterCriteria.instrumentID = null
    }
    this.filterCriteria.isSelfDirty = true
  
    if (!this.filterCriteria.regionID && !this.filterCriteria.assetClassID && !this.filterCriteria.strategyID && this.filterCriteria.instrumentProviders.length === 0) {
      this.filterCriteria.isSelfDirty = false
    }
  }

  
  public clearFilterCriteria() {
    this.filterCriteria = new FilterCriteria()
    this.filterCriteria.markOld(true)
  }
}
