import React from "react";
import { Neo, NeoGrid, Views } from "@singularsystems/neo-react";
import ProductsVM from "./ProductsVM";
import { observer } from "mobx-react";
import Funnel from "../../../assets/img/funnel.svg";
import ProductAccordion from "../Components/ProductAccordion";
import closeIcon from "../../../assets/img/close-icon.svg";
import BreadCrumb from "../../../App/Components/BreadCrumb";
import PurchaseView from "./Purchase";
import { Misc, NumberUtils } from "@singularsystems/neo-core";
import Cart from "../../../App/Components/Cart";
import Popover from "../../../App/Components/Popover";

@observer
export default class ProductView extends Views.ViewBase<ProductsVM> {

    constructor(props: unknown) {
        super("Products", ProductsVM, props);
    }

    public getBreadCrumbList() {
        return super.getBreadCrumbList();
    }

    public handleClick() {
        this.viewModel.showPopover = false;
    }

    private containerRef = React.createRef<HTMLDivElement>();

    render() {
        const viewModel = this.viewModel;

        return (
            <div className="product-container">
                <div className="header">
                    <BreadCrumb rootItem={{ label: "Home", link: "/" }} />
                    <div ref={this.containerRef}>
                        <Neo.Button variant="info" className="mr-2" tooltip={"Click to view cart"}
                            // onMouseLeave={e => { this.viewModel.showPopover = false }} onMouseDown={e => { this.viewModel.showPopover = true }}
                            onClick={() => { this.viewModel.showPopover = !this.viewModel.showPopover; }}>
                            <div className="icon-btn">
                                <i className="fa fa-shopping-cart mr-2" />
                                <span>{NumberUtils.format(this.viewModel.totalCartAmount, Misc.NumberFormat.CurrencyDecimals, "R")}</span>
                            </div>
                        </Neo.Button>

                        <Neo.Button
                            variant="info"
                            onClick={() =>
                                window.open(`${viewModel.researchPageUrl}`, "_blank")
                            }>
                            Research Page
                        </Neo.Button>
                    </div>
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

                {this.viewModel.showPopover && this.containerRef.current &&
                    <Popover
                        anchorElement={this.containerRef.current}
                        alignment="right"
                        yOffset={10}
                        xOffset={-180}
                        onHide={() => this.viewModel.showPopover = false}
                        onlyCloseOnMouseLeave>
                        {viewModel.cartDetailLookups.length > 0 &&
                            <div>
                                <NeoGrid.Grid items={viewModel.cartDetailLookups}>
                                    {(item, meta) => (
                                        <NeoGrid.Row>
                                            <NeoGrid.Column display={item.meta.instrumentName} />
                                            <NeoGrid.Column display={item.meta.amount} numProps={{ format: Misc.NumberFormat.CurrencyDecimals, currencySymbol: "R" }} />
                                            <NeoGrid.ButtonColumn showDelete onClick={() => viewModel.deleteCartItem(item.meta.instrumentID.value)} buttonSize="sm" />
                                        </NeoGrid.Row>
                                    )}
                                </NeoGrid.Grid>

                                <div className="row cart-buttons">
                                    <Neo.Button onClick={() => this.navigation.navigateToView(PurchaseView, { instrumentCode: "none" })} variant="info">Submit</Neo.Button>
                                    <Neo.Button onClick={() => viewModel.deleteCartItem(null)} variant="info">Delete All</Neo.Button>
                                </div>
                            </div>
                        }
                        {viewModel.cartDetailLookups.length === 0 &&
                            <span>Your cart is empty</span>
                        }
                    </Popover>}


                {/* <Neo.Modal
                    title={"Cart"}
                    show={this.viewModel.showCartModal}
                    size="lg"
                    onClose={() => this.viewModel.showCartModal = false}
                    buttons={[{ disabled: viewModel.cartDetailLookups.length === 0, text: "Submit", variant: "info", onClick: (c) => this.navigation.navigateToView(PurchaseView, { instrumentCode: "none" }) }]}>
                    {viewModel.cartDetailLookups.length > 0 &&
                        <div>
                            <NeoGrid.Grid items={viewModel.cartDetailLookups}>
                                {(item, meta) => (
                                    <NeoGrid.Row>
                                        <NeoGrid.Column display={item.meta.instrumentName} />
                                        <NeoGrid.Column display={item.meta.amount} numProps={{ format: Misc.NumberFormat.CurrencyDecimals, currencySymbol: "R" }} />
                                        <NeoGrid.ButtonColumn showDelete onClick={() => viewModel.deleteCartItem(item.meta.instrumentID.value)} buttonSize="sm" />
                                    </NeoGrid.Row>
                                )}
                            </NeoGrid.Grid>
                            <div className="cartmodal">
                                <Neo.Button onClick={() => viewModel.deleteCartItem(null)} variant="info">Delete All</Neo.Button>
                            </div>
                        </div>
                    }
                    {viewModel.cartDetailLookups.length === 0 &&
                        <span>This Cart is empty</span>
                    }
                </Neo.Modal> */}

            </div >
        );
    }
}