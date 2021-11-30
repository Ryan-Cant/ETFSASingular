import { observer } from 'mobx-react';
import React from 'react';
import InfoPanelBump from '../../assets/img/info-panel-bump.png';

interface IInfoPanelProps {
    onHide: () => void;
    beginHide?: boolean;
    arrowAnchorSelector: string;
}

@observer
export default class InfoPanel extends React.Component<IInfoPanelProps> {

    constructor(props: IInfoPanelProps) {
        super(props);

        this.onMouseDown = this.onMouseDown.bind(this);
    }

    private panelRef = React.createRef<HTMLDivElement>();
    private arrowRef = React.createRef<HTMLImageElement>();
    private timerHandle: any;

    componentDidMount() {
        window.addEventListener("mousedown", this.onMouseDown);

        if (this.panelRef.current) {
            const panelRect = this.panelRef.current.getBoundingClientRect();
            const height = window.innerHeight - panelRect.top;
            this.panelRef.current.style.minHeight = height + "px";
            this.panelRef.current.className += " show";

            if (this.arrowRef.current) {
                const anchor = document.querySelector(this.props.arrowAnchorSelector);
                if (anchor) {
                    const pointerRect = anchor.getBoundingClientRect();
                    const panelLeft = panelRect.left;
                    
                    this.arrowRef.current.style.left = Math.max(0, pointerRect.left - panelLeft - (pointerRect.width / 2) + 2) + "px";
                }
            }
        }
        
    }

    componentDidUpdate() {
        if (this.props.beginHide) {
            this.beginHide();
        }
    }

    componentWillUnmount() {
        window.removeEventListener("mousedown", this.onMouseDown);
        if (this.timerHandle) {
            clearTimeout(this.timerHandle);
        }
    }

    private onMouseDown(e: MouseEvent) {
        let target = e.target as HTMLElement | null;
        let level = 0;
        do {
            if (target === this.panelRef.current) {
                return;
            }
            target = target!.parentElement;
        }  while (target && ++level < 20)

        this.beginHide();
    }

    private beginHide() {
        if (this.panelRef.current) {
            this.panelRef.current.classList.remove("show");
            this.timerHandle = setTimeout(() => this.props.onHide(), 300);
        }
    }

    public render() {
        return (
            <div ref={this.panelRef} className="app-info-panel">
                <img ref={this.arrowRef} src={InfoPanelBump} alt="" className="info-panel-bump" />

                {this.props.children}
            </div>
        )
    }
}