import React from 'react';
import { observer } from 'mobx-react';
import { Neo, Views } from '@singularsystems/neo-react';
import { Attributes, NeoModel } from '@singularsystems/neo-core';

@NeoModel
export class TabsVM extends Views.ViewModelBase {

    @Attributes.OnChanged<TabsVM>(c => c.onSelectedTabChanged)
    public selectedTab = "Tab 2";

    private onSelectedTabChanged() {
        // tslint:disable-next-line: no-console
        console.log("Tab changed to: " + this.selectedTab);
    }
}

@observer
export default class Tabs extends Views.ViewBase<TabsVM> {

    constructor(props: unknown) {
        super("Tabs", TabsVM, props);
    }

    public render() {
        // Note: in a normal page you would place these tabs directly in the <TabContainer>. 
        // This page is re-using these tabs multiple times which is why they are defined as variables.
        const t1 = <Neo.Tab header="Tab 1">
            Raw denim you probably haven't heard of them jean shorts Austin. Nesciunt tofu stumptown aliqua, retro synth master cleanse. Mustache cliche tempor, 
            williamsburg carles vegan helvetica. Reprehenderit butcher retro keffiyeh dreamcatcher synth. Cosby sweater eu banh mi, qui irure terry richardson ex squid. 
            Aliquip placeat salvia cillum iphone. Seitan aliquip quis cardigan american apparel, butcher voluptate nisi qui.
        </Neo.Tab>;
        const t2 = <Neo.Tab header="Tab 2">
            Food truck fixie locavore, accusamus mcsweeney's marfa nulla single-origin coffee squid. Exercitation +1 labore velit, blog sartorial PBR leggings next level 
            wes anderson artisan four loko farm-to-table craft beer twee. Qui photo booth letterpress, commodo enim craft beer mlkshk aliquip jean shorts ullamco ad vinyl 
            cillum PBR. Homo nostrud organic, assumenda labore aesthetic magna delectus mollit. Keytar helvetica VHS salvia yr, vero magna velit sapiente labore stumptown. 
            Vegan fanny pack odio cillum wes anderson 8-bit, sustainable jean shorts beard ut DIY ethical culpa terry richardson biodiesel. Art party scenester stumptown, 
            tumblr butcher vero sint qui sapiente accusamus tattooed echo park.
        </Neo.Tab>;
        const t3 = <Neo.Tab header="Tab 3">
            Etsy mixtape wayfarers, ethical wes anderson tofu before they sold out mcsweeney's organic lomo retro fanny pack lo-fi farm-to-table readymade. Messenger bag 
            gentrify pitchfork tattooed craft beer, iphone skateboard locavore carles etsy salvia banksy hoodie helvetica. DIY synth PBR banksy irony. Leggings gentrify 
            squid 8-bit cred pitchfork. Williamsburg banh mi whatever gluten-free, carles pitchfork biodiesel fixie etsy retro mlkshk vice blog. Scenester cred you probably 
            haven't heard of them, vinyl craft beer blog stumptown. Pitchfork sustainable tofu synth chambray yr.
        </Neo.Tab>;

        return <div className="tabs-demo">
            <h2>Tabs</h2>

            <p>Note: The text in the tab content areas has been made lighter in this demo.</p>

            <div className="mt-4">
                <h5>Normal tabs</h5>
                <p>
                    Setting the <code>variant</code> prop to <code>tabs</code>, or leaving it unspecified will cause the tab headers look like tabs.<br />
                    Tabs can be disabled using the <code>disable</code> prop.
                </p>

                <Neo.TabContainer>
                    {t1} {t2} {t3}
                    <Neo.Tab header="Disabled" disabled>Should not see this.</Neo.Tab>
                </Neo.TabContainer>
            </div>

            <div className="mt-5">
                <h5>Pill tabs</h5>
                <p>Setting the <code>variant</code> prop to <code>pills</code> will cause the tab headers look like pills.</p>

                <Neo.TabContainer variant="pills">
                    {t1} {t2} {t3}
                </Neo.TabContainer>
            </div>

            <div className="mt-5">
                <h5>Link tabs</h5>
                <p>
                    Setting the <code>variant</code> prop to <code>none</code> will cause the tab headers look like normal links. 
                    In this example, the alignment is set to <code>center</code>. The alignment prop applies to all tab variants.
                </p>

                <Neo.TabContainer variant="none" align="center">
                    {t1} {t2} {t3}
                </Neo.TabContainer>
            </div>

            <div className="mt-5">
                <h5>Fill mode</h5>
                <p>
                    Setting the <code>fillMode</code> prop will cause the tabs headers to span the whole width of the screen. 
                    Available modes are <code>fill</code> and <code>justified</code>.
                </p>

                <Neo.TabContainer variant="pills" fillMode="fill">
                    {t1} {t2} {t3}
                    <Neo.Tab header="Tab with long name">Content of tab with long name</Neo.Tab>
                </Neo.TabContainer>
            </div>

            <div className="mt-5">
                <h5>Vertical</h5>
                <p>
                    Setting the <code>verticalSizes</code> prop will make the tab headers appear vertically to the left of the tab content.
                    The column size of the tab headers can be set per breakpoint. In this case, the tab will be horizontal below the medium breakpoint,
                    and will use 3 columns at or above medium.
                </p>

                <Neo.TabContainer variant="pills" verticalSizes={{ md: 3 }}>
                    {t1} {t2} {t3}
                </Neo.TabContainer>
            </div>

            <div className="mt-5">
                <h5>Icons</h5>
                <p>
                    Setting the <code>icon</code> prop on each tab will add an icon to the left of the tab header text.
                </p>

                <Neo.TabContainer>
                    {t1} {t2} {t3}
                    <Neo.Tab header="Icon Tab" icon="fa-chart-area">Content of icon tab</Neo.Tab>
                </Neo.TabContainer>
            </div>

            <div className="mt-5">
                <h5>Bind selected tab</h5>
                <p>
                    If you want to control the selected tab programatically, you can bind to the <code>selectedTab</code> property. The <code>selectedTab</code> is
                    refered to using its name rather than its index. If a <code>name</code> prop is not provided to a tab, its <code>header</code> prop will 
                    be used as the tab name.
                </p>
                <p>
                    Currently selected tab name is: <strong>{this.viewModel.selectedTab}</strong>
                    <Neo.Button size="sm" style={{ marginLeft: 15 }} onClick={() => this.viewModel.selectedTab = "Tab 1"}>Select tab 1</Neo.Button>
                </p>

                <Neo.TabContainer selectedTab={this.viewModel.meta.selectedTab}>
                    {t1} {t2} {t3}
                    <Neo.Tab header="Click me" name="CustomName">Fourth tab</Neo.Tab>
                </Neo.TabContainer>
            </div>
            
        </div>
    }
}