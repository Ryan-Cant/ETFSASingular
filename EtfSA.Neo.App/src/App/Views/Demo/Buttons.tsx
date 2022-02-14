import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { observable } from 'mobx';
import { ModalUtils } from '@singularsystems/neo-core';

const buttonVariants = ["primary", "secondary", "info", "success", "warning", "danger", "light", "dark", "link"];
const buttonIcons = ["power-off", "cogs", "info", "check", "warning", "radiation", "far-lightbulb", "moon", "link"];

@observer
export default class ButtonsDemo extends Views.ViewBase {

    @observable
    dropDownButtonVariant = "dark"

    constructor(props: unknown) {
        super("Buttons", Views.EmptyViewModel, props);

        this.changeVariant = this.changeVariant.bind(this);
    }

    changeVariant(e: React.MouseEvent<HTMLButtonElement, MouseEvent>, variant?: any) {
        if (variant) {
            this.dropDownButtonVariant = variant;
        } else {
            ModalUtils.showMessage("Button", "You clicked the main button, click a menu item to change the button style.");
        }
    }

    render() {
        

        let variantItems = buttonVariants.map((variant, index) => {
            return {
                text: variant,
                icon: buttonIcons[index],
                data: variant
            }
        });

        return (
            <div>
                <h2>Buttons</h2>

                <div className="mt-4">
                    <h5>Button variants</h5>
                    {buttonVariants.map((variant: any) => (
                        <React.Fragment key={variant}>
                            <Neo.Button data-tip={variant} variant={variant}>{variant}</Neo.Button> {" "}
                        </React.Fragment>

                    ))}
                </div>
                <div className="mt-5">
                    <h5>Outline</h5>
                    {buttonVariants.map((variant: any) => (
                        <React.Fragment key={variant}>
                            <Neo.Button variant={variant} isOutline>{variant}</Neo.Button> {" "}
                        </React.Fragment>
                    ))}
                </div>
                <div className="mt-5">
                    <h5>Large</h5>
                    {buttonVariants.map((variant: any) => (
                        <React.Fragment key={variant}>
                            <Neo.Button variant={variant} size="lg">{variant}</Neo.Button> {" "}
                        </React.Fragment>
                    ))}
                </div>
                <div className="mt-5">
                    <h5>Small</h5>
                    {buttonVariants.map((variant: any) => (
                        <React.Fragment key={variant}>
                            <Neo.Button variant={variant} size="sm">{variant}</Neo.Button> {" "}
                        </React.Fragment>
                    ))}
                </div>
                <div className="mt-5">
                    <h5>Icons</h5>
                    <p>
                        Neo button supports font-awesome 5 icons. To use a regular (outlined) icon, prefix the icon name with <code>far-</code>
                    </p>
                    <Neo.Button variant="secondary" icon="question-circle">question-circle</Neo.Button> {" "}
                    <Neo.Button variant="secondary" icon="far-question-circle">far-question-circle</Neo.Button> {" "}
                    <Neo.Button variant="secondary" icon="arrow-right" iconAlignment="right">right aligned</Neo.Button>
                </div>
                <div className="mt-5">
                    <h3>Drop downs</h3>

                    <div className="mt-4">
                        <h5>Normal</h5>

                        <p>
                            Normal drop down button. The click even of the button will be overridden, and will cause the drop down to appear.
                        </p>
                        <Neo.Button
                            onClick={() => alert("This won't appear")}
                            menuItems={
                                [{ text: "Click me!", icon: "mouse", onClick: () => ModalUtils.showMessage("Button", "You clicked an item.") },
                                { isDivider: true },
                                { text: "Item 2" },
                                { text: "Item 3" }]}>
                            Normal
                        </Neo.Button>
                    </div>
                    <div className="mt-5">
                        <h5>Split</h5>
                        <p>
                            Split drop down button. The button is split in 2, so that the click event of the main button is still available
                        </p>
                        <Neo.Button
                            variant="info"
                            onClick={() => ModalUtils.showMessage("Button", "You clicked the main button.")}
                            splitMenu
                            menuItems={
                                [{ header: "Header" },
                                { text: "Item 1" },
                                { text: "Item 2" },
                                { text: "Item 3" }]}>
                            Split
                        </Neo.Button>
                    </div>
                    
                    <div className="mt-5">
                        <h5>Item data</h5>
                        <p>
                            Items can share a single click event, by using the data property on each item. The data value is passed to the button click event if no click event is specified on the item.
                        </p>
                        <Neo.Button
                            icon="ice-cream"
                            menuItems={variantItems}
                            splitMenu
                            variant={this.dropDownButtonVariant as any}
                            onClick={this.changeVariant}>
                            Change style
                        </Neo.Button>
                    </div>
                </div>
            </div>
        )
    }
}