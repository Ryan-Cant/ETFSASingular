import React from 'react';
import { Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';

@observer
export default class ContactUsView extends Views.ViewBase {

    constructor(props: unknown) {
        super("Contact Us", Views.EmptyViewModel, props);
    }

    public render() {
        return (
            <div>
			    <h2>Contact Us</h2>
				
            </div>
        );
    }
}