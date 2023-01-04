import React from 'react';
import { observer } from 'mobx-react';
import { Neo } from "@singularsystems/neo-react";
import PopoutArrow from "../../assets/img/arrow.svg";

interface ICartProps {
    onHide: () => void;
    anchorElement: HTMLElement;
    yOffset: number;
}

@observer
export default class Cart extends React.Component<ICartProps> {

    constructor(props: ICartProps) {
        super(props);

        this.onMouseHover = this.onMouseHover.bind(this);
    }
    private show: boolean = false;

    private popoverRef = React.createRef<HTMLDivElement>();

    componentDidMount() {
        window.addEventListener("pointerover", this.onMouseHover);

        const anchor = this.props.anchorElement;

        if (this.popoverRef.current) {

            const anchorRect = anchor.getBoundingClientRect();
            const thisRect = this.popoverRef.current.getBoundingClientRect();

            const left =
                // this.props.alignment === "center" ?
                anchor.offsetLeft + (anchorRect.width / 2) - (thisRect.width / 2); //:
            // anchor.offsetLeft + anchorRect.width - thisRect.width;
            this.popoverRef.current.style.left = left + "px";

            const top = anchor.offsetTop + anchorRect.height + this.props.yOffset + 10; // Add arrow height
            this.popoverRef.current.style.top = top + "px";
        }

    }

    private onMouseHover(e: MouseEvent) {
        let target = e.target as HTMLElement | null;
        let level = 0;
        do {
            if (target === this.props.anchorElement || target === this.popoverRef.current) {
                return;
            }
            target = target!.parentElement;
        } while (target && ++level < 5)

        this.props.onHide();
    }

    public render() {
        return (
            <div ref={this.popoverRef} onClick={(e) => this.props.onHide()}>
                <img alt="" src={PopoutArrow} className={"popover-arrow arrow-" + "center"} />
                <div className="popover-body">
                    {this.props.children}
                </div>
                {/* <Neo.Modal title="Large Modal" size="lg" show={this.show} onClose={() => this.show = false}>This is a large modal.</Neo.Modal> */}
            </div>
        );
    }
}