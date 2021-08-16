import React from 'react';
import { observer } from 'mobx-react';
import { observable } from 'mobx';
import { ModalUtils, Misc, Model } from '@singularsystems/neo-core';
import { Neo, Views } from '@singularsystems/neo-react';

@observer
export default class ModalDemo extends Views.ViewBase {

    @observable.ref
    private showBasicModal = false;

    @observable.ref
    private showButtonModal = false;

    @observable.ref
    private showAcceptOnlyModal = false;

    @observable.ref
    private showCustomButtonModal = false;

    @observable.ref
    private showSmallModal = false;

    @observable.ref
    private showLargeModal = false;

    @observable.ref
    private showXlModal = false;

    @observable.ref
    private showOuterModal = false;

    @observable.ref
    private showInnerModal = false;

    constructor(props: unknown) {
        super("Modal", Views.EmptyViewModel, props);
    }

    private async showModal() {

        const modalResult = await ModalUtils.showYesNoCancel("Modal test", "Click a button, and view the console to see which button was clicked.");

        // tslint:disable-next-line: no-console
        console.log("Modal result was: " + modalResult);

        if (modalResult === Misc.ModalResult.Yes) {
            // Use the Misc.ModalResult enum when checking the return value.
        }
    }


    private async showInput() {
        
        const nameProperty = Model.ObservableProperty.required("Name", "");

        if (await ModalUtils.showOkCancel("What is your name?", 
            <Neo.FormGroup label="Type in your name below:" bind={nameProperty} />, nameProperty) === Misc.ModalResult.Yes)
        {
            ModalUtils.showMessage("Name", "Your name is " + nameProperty.value);
        }
    }

    public render() {
        return (
            <div>
                <h2>Modals</h2>

                <div className="mt-4">
                    <p>
                        The <code>Neo.Modal</code> component can be used to show a dialog in front of the rest of the page content.
                    </p>

                    <Neo.GridLayout alignItems="center">
                        <div>
                            <h6>Basic</h6>
                            <p>
                                The modal component is shown by passing true to the <code>show</code> prop. You must also provide an <code>onClose</code> callback prop
                                which will be called when the modal is dismissed. A modal is dismissed when its close or cancel buttons are clicked, or by clicking in 
                                the backdrop area outside of the modal.
                            </p>
                            <p>
                                The content of the <code>title</code> prop is displayed as the header, and the content between the <code>Neo.Modal</code> tags is displayed
                                in the modal body.
                            </p>
                        </div>
                        <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showBasicModal = true}>Show basic modal</Neo.Button>
                    </Neo.GridLayout>

                    

                    <Neo.Modal title="Basic Modal" show={this.showBasicModal} onClose={() => this.showBasicModal = false}>
                        This is the most basic modal.
                    </Neo.Modal>

                </div>

                <div className="mt-4">
                    <Neo.GridLayout alignItems="center">
                        <div>
                            <h6>Default buttons</h6>
                            <p>
                                You can show an accept button in addition to the close button by specifying the <code>acceptButton</code> prop. The close and accept
                                button take in the same props as the <code>Neo.Button</code> component, so you can customise the icon, text, colour and size of the buttons.
                            </p>
                        </div>
                        <div>
                            <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showButtonModal = true}>Show button modal</Neo.Button>
                        </div>
                        <div className="mt-3">
                            <p>The close button can be hidden by specifying <code>false</code> as the argument to <code>closeButton</code>. The cancel button can
                            also be hidden by setting <code>showCancelButton</code> to false.</p>
                        </div>
                        <div>
                            <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showAcceptOnlyModal = true}>Show accept only modal</Neo.Button>
                        </div>
                    </Neo.GridLayout>

                    <Neo.Modal title="Buttons Modal" show={this.showButtonModal} onClose={() => this.showButtonModal = false}
                        closeButton={{text: "Close me!", variant: "danger", isOutline: true}}
                        acceptButton={{text: "Accept", variant: "success"}}>
                        Look at these buttons:
                    </Neo.Modal>

                    <Neo.Modal title="Accept only modal" show={this.showAcceptOnlyModal} onClose={() => this.showAcceptOnlyModal = false}
                        closeButton={false}
                        showCancelButton={false}
                        acceptButton={{text: "Accept", variant: "success"}}>
                        This modal can only be accepted. Try click the backdrop area outside of the modal. This wont close the modal if <code>showCancelButton</code> is
                        set to false.
                    </Neo.Modal>
                </div>

                <div className="mt-4">
                    <Neo.GridLayout alignItems="center">
                        <div>
                            <h6>Custom buttons</h6>
                            <p>
                                You can specify custom buttons using the <code>buttons</code> prop. This property accepts an array of button objects, which contain the same
                                button options as a normal <code>Neo.Button</code>. The <code>close</code>, and <code>accept</code> props will be ignored if you use 
                                the <code>buttons</code> prop.
                            </p>
                        </div>
                        <div>
                            <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showCustomButtonModal = true}>Show custom button modal</Neo.Button>
                        </div>
                    </Neo.GridLayout>

                    <Neo.Modal title="Custom buttons" show={this.showCustomButtonModal} onClose={() => this.showCustomButtonModal = false}
                    buttons={
                        [{ text: "Green button", variant: "success"}, { text: "Blue button", variant: "info"}]
                    }>
                        These buttons were specified with the <code>buttons</code> prop.
                    </Neo.Modal>
                </div>

                <div className="mt-4">
                    <h6>Sizes</h6>
                    <Neo.GridLayout alignItems="center">
                        <div>
                            
                            <p>The size of the modal can be changed using the <code>size</code> prop. The default size is medium.</p>
                        </div>
                        <div>
                            <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showSmallModal = true}>Show small modal</Neo.Button> {" "}
                            <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showLargeModal = true}>Show large modal</Neo.Button> {" "}
                            <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showXlModal = true}>Show extra large modal</Neo.Button> {" "}
                        </div>
                    </Neo.GridLayout>

                    <Neo.Modal title="Small Modal" size="sm" show={this.showSmallModal} onClose={() => this.showSmallModal = false}>This is a small modal.</Neo.Modal>
                    <Neo.Modal title="Large Modal" size="lg" show={this.showLargeModal} onClose={() => this.showLargeModal = false}>This is a large modal.</Neo.Modal>
                    <Neo.Modal title="Extra Large Modal" size="xl" show={this.showXlModal} onClose={() => this.showXlModal = false}>This is an extra large modal.</Neo.Modal>
                </div>

                <div className="mt-4">
                    <Neo.GridLayout alignItems="center">
                        <div>
                            <h6>
                                Nested modals
                            </h6>
                            <p>
                                Modals can display additional modals. The most recent modal will be displayed at the top of the screen, with the rest displaying underneath.
                            </p>
                        </div>
                        <div>
                            <Neo.Button variant="secondary" icon="far-window-maximize" onClick={() => this.showOuterModal = true}>Show outer modal</Neo.Button>
                        </div>
                    </Neo.GridLayout>

                    <Neo.Modal title="Test Modal"
                        show={this.showOuterModal}
                        onClose={() => this.showOuterModal = false}
                        acceptButton={{ text: "Open", onClick: () => this.showInnerModal = true }}>
                        Click 'Open' to open another modal.
                    </Neo.Modal>

                    <Neo.Modal title="Inner Modal"
                        size="lg"
                        show={this.showInnerModal}
                        onClose={() => this.showInnerModal = false}>

                        This is the inner modal. 
                        <p className="mt-3">
                        The user can only interact with the top modal. Interaction with previous modals is disabled.
                        </p>
                        <p className="mt-3">
                            The backdrop area outside this modal will only dismiss if there is one modal displaying.
                        </p>
                    </Neo.Modal>
                </div>

                <div className="mt-4">
                    <h5>Modal utils</h5>
                    <p>
                        Sometimes you may want to show a modal using only code, without having to specify a <code>Neo.Modal</code> component and all the supporting
                        properties to show it.
                    </p>
                    <p>
                        The <code>ModalUtils</code> class in the neo-core package supports the following modals.
                    </p>
                    <ul>
                        <li>
                            <code>ModalUtils.showMessage</code> - Similar to <code>alert</code>. Shows the user a message an allows them to dismiss the message.
                            {" "}<Neo.Button size="sm" onClick={() => ModalUtils.showMessage("Hello", "This is a message")}>Show</Neo.Button>
                        </li>
                        <li>
                            <code>ModalUtils.showYesNo</code> - Shows a message and yes and no buttons. The top right cancel button is hidden.
                            {" "}<Neo.Button size="sm" onClick={() => ModalUtils.showYesNo("Question", "Are you sure?")}>Show</Neo.Button>
                        </li>
                        <li>
                            <code>ModalUtils.showYesNoCancel</code> - Shows a message with yes, no and cancel buttons. The top right cancel button is also visible.
                            {" "}<Neo.Button size="sm" onClick={() => ModalUtils.showYesNoCancel("Question", "Are you sure?")}>Show</Neo.Button>
                        </li>
                        <li>
                            <code>ModalUtils.showModal</code> - Allows you to show a modal with the same options as a normal modal defined using component markup.
                            {" "}<Neo.Button size="sm" onClick={() => ModalUtils.showModal("Custom", "This modal was created without any markup.", 
                                    { size:"sm", buttons: [{text: "Green", variant: "success"}, {text: "Yellow", variant: "warning"}, {text: "Red", variant: "danger"}]})}>Show</Neo.Button>
                        </li>
                    </ul>
                    <p>
                        The first three methods above provide a <code>{"Promise<ModalResult>"}</code> return value. This allows you to asyncronously show the modal, 
                        and <code>await</code> the result.<br/>
                        <code>ModalUtils.showModal</code> does not return a promise, because you define the buttons. You must therefore provide the callbacks in the button 
                        options to handle button clicks.<br />

                        {" "}<Neo.Button variant="secondary" size="sm" onClick={() => this.showModal()}>Example</Neo.Button>
                    </p>
                </div>
                <div className="mt-4">
                    <h5>Input box</h5>
                    <p>
                        Sometimes you may need the user to enter a piece of information when performing an action. E.g. asking for a reason when cancelling or rejecting something.
                        This can be done using the <code>ModalUtils.showOkCancel</code> method. You can pass in a template with one or more input controls.
                        The modal will perform validation, and prevent the ok button being pressed if you provide the <code>model</code> argument.<br />
                        Click the example button, and then try submit the dialog without entering a value.
                    </p>
                    <Neo.Button variant="secondary" size="sm" onClick={() => this.showInput()}>Example</Neo.Button>
                </div>
            </div>
        )
    }
}