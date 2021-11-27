import { observer } from 'mobx-react';
import React from 'react';
import InfoPanelBump from '../../assets/img/info-panel-bump.png';

interface IInfoPanelProps {
    onHide: () => void;
    beginHide?: boolean;
}

@observer
export default class InfoPanel extends React.Component<IInfoPanelProps> {

    constructor(props: IInfoPanelProps) {
        super(props);

        this.onMouseDown = this.onMouseDown.bind(this);
    }

    private panelRef = React.createRef<HTMLDivElement>();

    componentDidMount() {
        window.addEventListener("mousedown", this.onMouseDown);

        if (this.panelRef.current) {
            const height = window.innerHeight - this.panelRef.current.getBoundingClientRect().top;
            this.panelRef.current.style.minHeight = height + "px";
            this.panelRef.current.className += " show";
        }
    }

    componentDidUpdate() {
        if (this.props.beginHide) {
            this.beginHide();
        }
    }

    componentWillUnmount() {
        window.removeEventListener("mousedown", this.onMouseDown);
    }

    private onMouseDown(e: MouseEvent) {
        let target = e.target as HTMLElement | null;
        let level = 0;
        do {
            if (target === this.panelRef.current) {
                return;
            }
            target = target!.parentElement;
        }  while (target && ++level < 10)

        this.beginHide();
    }

    private beginHide() {
        if (this.panelRef.current) {
            this.panelRef.current.classList.remove("show");
            setTimeout(() => this.props.onHide(), 300);
        }
    }

    public render() {
        return (
            <div ref={this.panelRef} className="app-info-panel">
                <img src={InfoPanelBump} alt="" className="info-panel-bump" />

                {this.props.children}
            </div>
        )
    }
}