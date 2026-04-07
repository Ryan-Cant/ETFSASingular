import React from 'react';
import { observer } from 'mobx-react';
import { Views } from '@singularsystems/neo-react';
import ReportingVM from './ReportingVM';

class ReportingViewParams { }

@observer
export default class ReportingView extends Views.ViewBase<ReportingVM, ReportingViewParams> {

    public static params = new ReportingViewParams();

    constructor(props: unknown) {
        super("Reports", ReportingVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="reporting-view" style={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
                <h2>Reports</h2>
                <p className="text-muted mb-3">
                    Reports are managed through the Neo Reporting framework.
                </p>
                <iframe
                    src={vm.reportingUrl}
                    title="Neo Reporting"
                    style={{ flex: 1, width: '100%', minHeight: '600px', border: 'none' }}
                />
            </div>
        );
    }
}
