import React from 'react';
import { Views } from '@singularsystems/neo-react';
import ChooseAccountTypeVM from './ChooseAccountTypeVM';
import { observer } from 'mobx-react';

@observer
export default class ChooseAccountTypeView extends Views.ViewBase<ChooseAccountTypeVM> {

    constructor(props: unknown) {
        super("Choose Account Type", ChooseAccountTypeVM, props);
    }

    public render() {
        return (
            <div>
			    <h2>Choose Account Type</h2>
				
            </div>
        );
    }
}