import React from "react";
import { observer } from "mobx-react";
import RegisterVM from "../RegisterVM";

export interface IKYCDDScriptLoaderComponentProps {
    viewModel: RegisterVM;
}

@observer
export default class KYCDDScriptLoaderComponent extends React.Component<IKYCDDScriptLoaderComponentProps> {
    
    private containerRef: React.RefObject<HTMLDivElement>;

    constructor(props: IKYCDDScriptLoaderComponentProps) {
        super(props);
        this.containerRef = React.createRef();
    }

    componentDidMount() {
        if (!this.containerRef.current) return;
    
        const { investor } = this.props.viewModel;
        if (!investor || !investor.externalRegistrationID) {
            return;
        }

        window.addEventListener("message", this.handleMessage);
    
        const script = document.createElement("script");
        script.src = "https://iframe.kycdd.co.za/js/load.js";
        script.async = true;
        script.setAttribute("data-workflow_id", "9e031909-2799-44b9-b3a4-8620f536c7f7");
        script.setAttribute("data-client_id", investor.externalRegistrationID);
    
        this.containerRef.current.appendChild(script);

    }

    componentWillUnmount() {
        if (this.containerRef.current) {
            this.containerRef.current.innerHTML = "";
            window.removeEventListener("message", this.handleMessage);
        }
    }

    handleMessage = (event: MessageEvent) => {
        console.log("Received message:", event.data);

        // Handle event data
        if (typeof event.data === "object" && 
            Object.keys(event.data).length === 1) {
           // to be used for events sent to the parent window
        }
    };

    render() {
        return <div ref={this.containerRef} className="kycdd-container"></div>;
    }
}
