import React from 'react';
import { observer } from 'mobx-react';

interface ICartProps {

}

@observer
export default class Cart extends React.Component<ICartProps> {

    constructor(props: ICartProps) {
        super(props);
    }

    public render() {
        return (
            <div>

            </div>
        );
    }
}