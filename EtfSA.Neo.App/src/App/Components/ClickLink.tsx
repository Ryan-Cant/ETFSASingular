import React from 'react';

interface IClickLinkProps extends React.DetailedHTMLProps<React.HTMLProps<HTMLAnchorElement>, HTMLAnchorElement> {
    onClick: (e: React.MouseEvent<HTMLAnchorElement>) => void;
}

export default class ClickLink extends React.Component<IClickLinkProps> {

    constructor(props: IClickLinkProps) {
        super(props);

        this.onClick = this.onClick.bind(this);
    }

    private onClick(e: React.MouseEvent<HTMLAnchorElement>) {
        e.preventDefault();

        this.props.onClick(e);
    }

    public render() {
        const { onClick, ...rest } = this.props;

        return <a href="/" {...rest} onClick={this.onClick}>{this.props.children}</a>
    }
}