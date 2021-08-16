import React from 'react';
import { Views } from '@singularsystems/neo-react';
import PersonalDetailsVM from './PersonalDetailsVM';
import { observer } from 'mobx-react';

@observer
export default class PersonalDetailsView extends Views.ViewBase<PersonalDetailsVM> {

    constructor(props: unknown) {
        super("Personal Details", PersonalDetailsVM, props);
    }

    public render() {
        return (
            <div>
			    <h2>Personal Details</h2>
				
            </div>
        );
    }
}