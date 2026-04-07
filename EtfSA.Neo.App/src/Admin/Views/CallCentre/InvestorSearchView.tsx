import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import InvestorSearchVM from './InvestorSearchVM';
import { IInvestorSearchResultDto } from '../../ApiClients/CallCentreApiClient';

class InvestorSearchViewParams { }

@observer
export default class InvestorSearchView extends Views.ViewBase<InvestorSearchVM, InvestorSearchViewParams> {

    public static params = new InvestorSearchViewParams();

    constructor(props: unknown) {
        super("Investor Search", InvestorSearchVM, props);
    }

    protected viewParamsUpdated() { }

    private renderPersonalDetails(investor: IInvestorSearchResultDto) {
        return (
            <Neo.GridLayout md={2} withGaps>
                <div>
                    <div className="mb-2"><strong>First Name:</strong> {investor.firstName}</div>
                    <div className="mb-2"><strong>Last Name:</strong> {investor.lastName}</div>
                    <div className="mb-2"><strong>ID Number:</strong> {investor.idNumber}</div>
                </div>
                <div>
                    <div className="mb-2"><strong>Email:</strong> {investor.emailAddress}</div>
                    <div className="mb-2"><strong>Cell Number:</strong> {investor.cellNumber}</div>
                    <div className="mb-2"><strong>Status:</strong> {investor.status}</div>
                </div>
            </Neo.GridLayout>
        );
    }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="investor-search-view">
                <Neo.Card title="Investor Search" icon="fa-search"
                    headerElements={
                        <Neo.Form model={vm.searchCriteria} onSubmit={() => vm.search()} className="d-flex align-items-center">
                            <Neo.FormGroup bind={vm.searchCriteria.meta.searchTerm} placeholder="Search by name, ID number, or email..." suppressLabel className="me-2 mb-0" style={{ minWidth: '300px' }} />
                            <Neo.Button variant="primary" isSubmit disabled={vm.taskRunner.isBusy} size="sm">
                                <i className="fas fa-search me-1" /> Search
                            </Neo.Button>
                        </Neo.Form>
                    }>
                    <NeoGrid.Grid<IInvestorSearchResultDto> items={vm.investors} keyProperty="investorId" isStriped showHover>
                        {(inv) => (
                            <NeoGrid.RowGroup>
                                <NeoGrid.Row onClick={() => vm.selectInvestor(inv)} bodyClassName={vm.selectedInvestor?.investorId === inv.investorId ? 'table-active' : ''}>
                                    <NeoGrid.Column label="Name">{inv.firstName} {inv.lastName}</NeoGrid.Column>
                                    <NeoGrid.Column label="ID Number">{inv.idNumber}</NeoGrid.Column>
                                    <NeoGrid.Column label="Email">{inv.emailAddress}</NeoGrid.Column>
                                    <NeoGrid.Column label="Cell" hideBelow="md">{inv.cellNumber}</NeoGrid.Column>
                                    <NeoGrid.Column label="Status">{inv.status}</NeoGrid.Column>
                                </NeoGrid.Row>
                                <NeoGrid.ChildRow isExpanded={vm.selectedInvestor?.investorId === inv.investorId} isFullWidth>
                                    <Neo.TabContainer variant="tabs">
                                        <Neo.Tab header="Personal Details" name="personal">
                                            <div className="p-3">
                                                {this.renderPersonalDetails(inv)}
                                            </div>
                                        </Neo.Tab>
                                        <Neo.Tab header="Portfolios" name="portfolios">
                                            <div className="p-3"><p className="text-muted">Portfolios list goes here</p></div>
                                        </Neo.Tab>
                                        <Neo.Tab header="Politically Exposed" name="pep">
                                            <div className="p-3"><p className="text-muted">Politically Exposed information goes here</p></div>
                                        </Neo.Tab>
                                        <Neo.Tab header="Foreign Tax" name="foreignTax">
                                            <div className="p-3"><p className="text-muted">Foreign Tax information goes here</p></div>
                                        </Neo.Tab>
                                        <Neo.Tab header="Documents" name="documents">
                                            <div className="p-3"><p className="text-muted">Documents list goes here</p></div>
                                        </Neo.Tab>
                                        <Neo.Tab header="Comm. Preferences" name="comms">
                                            <div className="p-3"><p className="text-muted">Communication Preferences go here</p></div>
                                        </Neo.Tab>
                                        <Neo.Tab header="Linked Investors" name="linked">
                                            <div className="p-3"><p className="text-muted">Linked Investors list goes here</p></div>
                                        </Neo.Tab>
                                    </Neo.TabContainer>
                                </NeoGrid.ChildRow>
                            </NeoGrid.RowGroup>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>
            </div>
        );
    }
}
