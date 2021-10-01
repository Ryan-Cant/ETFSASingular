import React from "react";
import { Neo, Views } from '@singularsystems/neo-react';
import DropDownModel, { EnumItems } from "../../../Models/Demo/DropDownModel";
import { EnumHelper, Data } from '@singularsystems/neo-core';
import DemoApiClient from '../../../Models/Demo/DemoApiClient';
import { observer } from 'mobx-react';

@observer
export default class DropDownDemo extends Views.ViewBase {

    constructor(props: unknown) {
        super("Select & Radio List", Views.EmptyViewModel, props);

    }

    private demoApiClient = new DemoApiClient();

    private countryDataSource = new Data.ApiClientDataSource(this.demoApiClient.getDropDownList);

    private model = new DropDownModel();    

    private items = [
        { itemId: 1, itemName: "Item 1", itemDescription: "Item 1 description" },
        { itemId: 2, itemName: "Item 2", itemDescription: "Item 2 description" },
        { itemId: 3, itemName: "Item 3", itemDescription: "Item 3 description" }]

    public render() {
        return (
            <div className="container-xl">
                <h2>Select</h2>

                <div className="mt-4">
                    <p>
                        The <code>Neo.DropDown</code> component renders a simple html <code>select</code> element for displaying a list of
                        items in a drop down.
                    </p>
                    <p>
                        Advantages and disadvantages of using an html <code>select</code> element instead of a custom drop down component:
                    </p>
                    <Neo.GridLayout>
                        <div>
                            <strong>Advantages</strong>
                            <ul>
                                <li><code>Select</code> is a native control. The operating system or browser will display the select the same as most other apps the user is used to using.</li>
                                <li>This includes phones, where the phone will display a native ui to select an item.</li>
                            </ul>
                        </div>
                        <div>
                            <strong>Disadvantages</strong>
                            <ul>
                                <li>Limited functionality, including difficulty overriding styling.</li>
                                <li>Can only be used for short lists due to the following reasons:
                                    <ul>
                                        <li>You will have to load all the data and provide it to the drop down up front. The data cannot be incrementally loaded.</li>
                                        <li>The user has no way to search for an item apart from scanning through the list of items.</li>
                                        <li>When used in a grid, each drop down item is rendered for each row of the grid, slowing down initial rendering.</li>
                                    </ul>
                                </li>
                            </ul>
                        </div>
                    </Neo.GridLayout>
                </div>

                <div className="mt-4">
                    <h5>Usage</h5>

                    <Neo.GridLayout>
                        <div>
                            <p>
                                To render a form group as a drop down, specify the <code>select</code> prop. The simplest usage is to pass an array of items.
                                The first numeric property will be used as the value member. The first string property that doesn't end with <code>id</code> will be used as the display member.
                            </p>
                            <p>
                                You can also specify the display and value member, but they are not required.
                            </p>
                        </div>
                        <div>
                            <Neo.FormGroup bind={this.model.meta.selectedItem} select={{ items: this.items }} />
                        </div>
                    </Neo.GridLayout>

                    <h6>Async data</h6>
                    <Neo.GridLayout>
                        <div>
                            If your data comes from a data source such as the app data cache, or an async data source, you can use the <code>itemSource</code> prop. 
                            The select will initially render empty (with a loading spinner), and then render the items once the data has loaded.
                        </div>
                        <div>
                            <Neo.FormGroup bind={this.model.meta.country} select={{ itemSource: this.countryDataSource }} />
                            <Neo.Button size="sm" onClick={() => this.countryDataSource.fetchDataAsync()}>Reload</Neo.Button>
                        </div>
                    </Neo.GridLayout>
                </div>

                <div className="mt-4">
                    <h6>Enums</h6>

                    <Neo.GridLayout>
                        <div>
                            You can use the <code>EnumHelper</code> class to convert an enum to a list and pass this as the <code>items</code> prop.
                            You can also use the <code>EnumHelper</code> class to change the display text of each enum item.
                        </div>
                        <div>
                            <Neo.DropDown bind={this.model.meta.selectedItemEnum} select={{ items: EnumHelper.asList(EnumItems)}} />
                        </div>
                    </Neo.GridLayout>
                </div>

                <div className="mt-4">
                    <h6>Blank item</h6>

                    <Neo.GridLayout>
                        <div>
                            <p>
                                On initial render of the drop down, if the bound property is null, a blank item will be shown in the drop down list.
                                This is because the text that displays in the 'closed' state cannot be disconnected from the drop down items.
                                Once you select an item (or if the bound property is not null), the blank item is removed. (Look at the first drop down in the demo to see this.)
                            </p>
                            <p>
                                This means that the user cannot de-select the item. To always show a blank item, add <code>@Attributes.Nullable()</code> to
                                the bound property, or set the <code>allowNulls</code> prop.
                            </p>
                        </div>
                        <div>
                            <Neo.DropDown bind={this.model.meta.selectedItem} select={{ items: this.items, allowNulls: true }} />
                        </div>
                    </Neo.GridLayout>
                </div>

                <div className="mt-5">
                    <h3>Radio list</h3>
                    <p>
                        A radio button list works similarly to a drop down. You have a list of items, where the id of the selected item is bound to a property.
                    </p>
                    
                </div>

                <div>
                    <h5>Usage</h5>
                    <Neo.GridLayout>
                        <div>
                            Form groups, and the <code>Neo.RadioList</code> component can be controlled using the <code>radioList</code> prop. 
                            Since a radio list is much more likely to be used with an enum, an <code>enumType</code> prop is available to specify the radio items. 
                            You can also use the <code>items</code> prop to provide an array of items. <br /> 
                            The display and value member detection work the same way as the drop down.
                        </div>
                        <div>
                            <Neo.RadioList bind={this.model.meta.selectedItemEnum} radioList={{ enumType: EnumItems }} />
                        </div>
                    </Neo.GridLayout>
                </div>

                <div className="mt-4">
                    <h6>Form group</h6>
                    <Neo.GridLayout>
                        <div>
                            To align the label of the form group with the first item of the radio list, specify <code>pt-0</code> on the label class.
                        </div>
                        <div>
                            <Neo.FormGroupInline bind={this.model.meta.selectedItemEnum} radioList={{ enumType: EnumItems }} labelProps={{ className: "pt-0"}} />
                        </div>
                    </Neo.GridLayout>
                </div>

                <div className="mt-4">
                    <h6>Horizontal</h6>
                    <Neo.GridLayout>
                        <div>
                            For a horizontal (inline) list, set <code>inline</code> to <code>true</code>.
                        </div>
                        <div>
                            <Neo.FormGroup bind={this.model.meta.selectedItemEnum} radioList={{ enumType: EnumItems, inline: true }} />
                        </div>
                    </Neo.GridLayout>
                </div>

                <div className="mt-4">
                    <h6>Boolean Id</h6>
                    <Neo.GridLayout>
                        <div>
                            You can also bind a radio list to a boolean property by passing two items with a true and false id. This may be more user friendly
                            than a checkbox if the display values are not simply yes / no.
                        </div>
                        <div>
                            <Neo.RadioList bind={this.model.meta.isSell} radioList={{ items: [{ id: false, text: "Buy"}, { id: true, text: "Sell" }], inline: true }} />
                        </div>
                    </Neo.GridLayout>
                </div>
                
            </div>
        )
    }
}