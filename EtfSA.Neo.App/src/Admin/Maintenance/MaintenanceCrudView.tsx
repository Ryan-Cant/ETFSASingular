import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid } from '@singularsystems/neo-react';
import MaintenanceCrudVM from './MaintenanceCrudVM';
import { IMaintenanceEntityConfig, IMaintenanceField } from './MaintenanceEntityConfig';

interface IMaintenanceCrudViewProps {
    config: IMaintenanceEntityConfig;
}

@observer
export default class MaintenanceCrudView extends React.Component<IMaintenanceCrudViewProps> {

    private viewModel: MaintenanceCrudVM;

    constructor(props: IMaintenanceCrudViewProps) {
        super(props);
        this.viewModel = new MaintenanceCrudVM();
        this.viewModel.setConfig(props.config);
    }

    public async componentDidMount() {
        await this.viewModel.loadData();
    }

    public componentDidUpdate(prevProps: IMaintenanceCrudViewProps) {
        if (prevProps.config.slug !== this.props.config.slug) {
            this.viewModel.setConfig(this.props.config);
            this.viewModel.loadData();
        }
    }

    public render() {
        const vm = this.viewModel;
        const config = vm.entityConfig;

        return (
            <div className="maintenance-crud-view">
                <Neo.Card title={config.displayName} icon="fa-wrench"
                    headerElements={
                        <Neo.Button variant="success" size="sm" onClick={() => vm.onAddClick()}>
                            <i className="fa fa-plus me-1" /> Add {config.displayName}
                        </Neo.Button>
                    }>

                    <div className="mb-3">
                        <Neo.FormGroup bind={vm.searchCriteria.meta.searchTerm} placeholder={`Search ${config.displayName}...`} suppressLabel />
                    </div>

                    <NeoGrid.Grid items={vm.filteredItems} keyProperty={config.idField as any} isStriped showHover>
                        {(item: Record<string, unknown>) => (
                            <NeoGrid.Row>
                                {config.columns.map(col => (
                                    <NeoGrid.Column key={col.key} label={col.label} width={col.width}>
                                        {this.formatCell(item[col.key], col.type)}
                                    </NeoGrid.Column>
                                ))}
                                <NeoGrid.ButtonColumn label="Actions" width={100}>
                                    <Neo.Button size="sm" variant="info" onClick={() => vm.onEditClick(item)} className="me-1">
                                        <i className="fa fa-edit" />
                                    </Neo.Button>
                                    <Neo.Button size="sm" variant="danger" onClick={() => vm.onDeleteClick(item)}>
                                        <i className="fa fa-trash" />
                                    </Neo.Button>
                                </NeoGrid.ButtonColumn>
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {vm.editItem && (
                    <Neo.Modal
                        title={vm.isNew ? `Add ${config.displayName}` : `Edit ${config.displayName}`}
                        show={!!vm.editItem}
                        onClose={() => vm.editItem = null}
                        buttons={[{ text: "Save", onClick: () => vm.save(), disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <div>
                            {config.fields.filter(f => !f.readOnly || !vm.isNew).map(field => (
                                this.renderField(field, vm.editItem!)
                            ))}
                        </div>
                    </Neo.Modal>
                )}

                {vm.deleteConfirmItem && (
                    <Neo.Modal
                        title={`Delete ${config.displayName}`}
                        show={!!vm.deleteConfirmItem}
                        onClose={() => vm.cancelDelete()}
                        buttons={[{ text: "Delete", onClick: () => vm.confirmDelete(), variant: "danger", disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <p>Are you sure you want to delete this {config.displayName.toLowerCase()}?</p>
                    </Neo.Modal>
                )}
            </div>
        );
    }

    private renderField(field: IMaintenanceField, item: Record<string, unknown>): React.ReactNode {
        const value = item[field.key];
        const onChange = (val: unknown) => { item[field.key] = val; };

        switch (field.type) {
            case 'boolean':
                return (
                    <div className="form-check mb-3" key={field.key}>
                        <input
                            className="form-check-input"
                            type="checkbox"
                            checked={!!value}
                            onChange={(e) => onChange(e.target.checked)}
                            id={`field-${field.key}`}
                        />
                        <label className="form-check-label" htmlFor={`field-${field.key}`}>{field.label}</label>
                    </div>
                );
            case 'number':
                return (
                    <div className="mb-3" key={field.key}>
                        <label className="form-label">{field.label}{field.required && ' *'}</label>
                        <input
                            className="form-control"
                            type="number"
                            value={(value as number) ?? ''}
                            onChange={(e) => onChange(e.target.value ? Number(e.target.value) : null)}
                            required={field.required}
                        />
                    </div>
                );
            case 'date':
                return (
                    <div className="mb-3" key={field.key}>
                        <label className="form-label">{field.label}{field.required && ' *'}</label>
                        <input
                            className="form-control"
                            type="date"
                            value={value ? String(value).substring(0, 10) : ''}
                            onChange={(e) => onChange(e.target.value)}
                            required={field.required}
                        />
                    </div>
                );
            default:
                return (
                    <div className="mb-3" key={field.key}>
                        <label className="form-label">{field.label}{field.required && ' *'}</label>
                        <input
                            className="form-control"
                            type="text"
                            value={(value as string) ?? ''}
                            onChange={(e) => onChange(e.target.value)}
                            required={field.required}
                            maxLength={field.maxLength}
                            readOnly={field.readOnly}
                        />
                    </div>
                );
        }
    }

    private formatCell(value: unknown, type?: string): React.ReactNode {
        if (value == null) {
            return '-';
        }
        switch (type) {
            case 'boolean': return value ? 'Yes' : 'No';
            case 'date': return new Date(value as string).toLocaleDateString();
            case 'currency': return `R ${Number(value).toFixed(2)}`;
            case 'number': return Number(value).toLocaleString();
            default: return String(value);
        }
    }
}
