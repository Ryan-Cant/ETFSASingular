import React from 'react';
import DocumentPanelVM from './DocumentPanelVM';
import { observer } from 'mobx-react';
import { InfoPanel, InfoPanelColumn } from '../../App/Components/InfoPanel';
import { Neo } from '@singularsystems/neo-react';

interface IDocumentPanelProps {
    viewModel: DocumentPanelVM;
}

@observer
export default class DocumentPanel extends React.Component<IDocumentPanelProps> {

    public render() {
        const viewModel = this.props.viewModel;

        return (
            <div>
                <InfoPanel controller={viewModel.panelController} arrowAnchorSelector=".user-documents-icon">
                    <InfoPanelColumn name="Home" backToText="Downloads">
                        <h4>Downloads</h4>

                        {this.renderMainLink("Tax Certificate", () => {}, "fa fa-download")}
                        {this.renderMainLink("Statement", () => viewModel.beginViewStatement())}

                        {this.renderMainLink("Investment Mandate", () => {})}
                    </InfoPanelColumn>

                    <InfoPanelColumn name="Statement" renderBackLink>
                        {this.renderStatementCriteria()}
                    </InfoPanelColumn>
                    
                </InfoPanel>
            </div>
        );
    }

    private renderMainLink(text: string, onClick: () => void, icon?: string) {
        return (
            <a className="link-with-arrow" href="/" onClick={e => { e.preventDefault(); onClick();}}>
                {text} <i className={"fa fa-fw " + (icon ?? "fa-angle-right")} />
            </a>
        )
    }

    private renderStatementCriteria() {
        const viewModel = this.props.viewModel,
            criteria = viewModel.statementCriteria;

        return (
            <div>
                <h4>Statement</h4>
                <Neo.Form model={criteria} className="mt-4" onSubmit={() => viewModel.downloadStatement()}>
                    <Neo.FormGroup bind={criteria.meta.portfolioTypeId} select={{ items: viewModel.appInvestorData.investor?.portfolioList, valueMember: "portfolioTypeID" }} />
                    <Neo.FormGroup bind={criteria.meta.startDate} />
                    <Neo.FormGroup bind={criteria.meta.endDate} />

                    <div className="text-right mt-4">
                        <Neo.Button task={viewModel.statementTask} isSubmit>Download</Neo.Button>
                    </div>
                </Neo.Form>
                
            </div>
        )
    }
}