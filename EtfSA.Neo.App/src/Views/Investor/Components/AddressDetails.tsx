import { Neo } from '@singularsystems/neo-react';
import React from 'react';
import InvestorAddressDetail from '../../../Models/Base/InvestorAddressDetail';

interface IAddressDetailsProps {
    addressDetail: InvestorAddressDetail;
    maxColumns: 1 | 2;
}

export default class AddressDetails extends React.Component<IAddressDetailsProps> {

    public render() {
        const { addressDetail, maxColumns } = this.props;

        return (
            <div>
                <Neo.GridLayout md={1} lg={1}  >
                    <Neo.FormGroup bind={addressDetail.meta.addressLine1} label={"Building or complex"} />
                    <Neo.FormGroup bind={addressDetail.meta.addressLine2} label={"Street address 1"} />
                    <Neo.FormGroup bind={addressDetail.meta.addressLine3} label={"Street address 2"} />
                    <Neo.FormGroup bind={addressDetail.meta.suburb} />
                    <Neo.FormGroup bind={addressDetail.meta.city} />
                </Neo.GridLayout>
                <Neo.GridLayout md={maxColumns} >
                    <Neo.FormGroup bind={addressDetail.meta.provinceID} select={{ itemSource: this.viewModel.dataCache.provinces }} />
                    <Neo.FormGroup bind={addressDetail.meta.postalCode} maxLength={10} />
                </Neo.GridLayout>
            </div> 
        )
    }
}