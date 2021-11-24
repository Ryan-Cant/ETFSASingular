import React from 'react';
import { Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';

@observer
export default class FAQView extends Views.ViewBase {

    constructor(props: unknown) {
        super("FAQ", Views.EmptyViewModel, props);
    }

    public render() {
        return (
            <div>
			    <h2>FAQ</h2>
				
            </div>
        );
    }
}