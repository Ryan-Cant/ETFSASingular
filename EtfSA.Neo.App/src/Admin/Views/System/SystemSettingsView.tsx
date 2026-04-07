import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import SystemSettingsVM from './SystemSettingsVM';
import { ISystemSettingValue } from '../../ApiClients/SystemApiClient';

class SystemSettingsViewParams { }

@observer
export default class SystemSettingsView extends Views.ViewBase<SystemSettingsVM, SystemSettingsViewParams> {

    public static params = new SystemSettingsViewParams();

    constructor(props: unknown) {
        super("System Settings", SystemSettingsVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="system-settings-view">
                <Neo.Card title="System Settings" icon="fa-cogs"
                    headerElements={
                        <Neo.Button variant="success" size="sm" onClick={() => vm.onAddCategoryClick()}>
                            <i className="fa fa-plus me-1" /> Add Category
                        </Neo.Button>
                    }>

                    <Neo.GridLayout md={1} lg={2} withGaps>
                        <Neo.Card title="Categories">
                            {vm.settings.map(setting => (
                                <div
                                    key={setting.settingKey}
                                    className={`d-flex justify-content-between align-items-center p-2 mb-1 rounded ${vm.selectedCategory?.settingKey === setting.settingKey ? 'bg-primary bg-opacity-10 border border-primary' : 'border'}`}
                                    style={{ cursor: 'pointer' }}
                                    onClick={() => vm.selectCategory(setting)}>
                                    <div>
                                        <strong>{setting.settingKey}</strong>
                                        <br />
                                        <small className="text-muted">{setting.description}</small>
                                    </div>
                                    <Neo.Button
                                        size="sm"
                                        variant="danger"
                                        onClick={(e: React.MouseEvent) => { e.stopPropagation(); vm.onDeleteCategoryClick(setting.settingKey); }}>
                                        <i className="fa fa-trash" />
                                    </Neo.Button>
                                </div>
                            ))}
                            {vm.settings.length === 0 && (
                                <p className="text-muted text-center mb-0">No categories found.</p>
                            )}
                        </Neo.Card>

                        {!vm.selectedCategory && (
                            <Neo.Card title="Values">
                                <p className="text-muted mb-0">Select a category to view its settings.</p>
                            </Neo.Card>
                        )}

                        {vm.selectedCategory && (
                            <Neo.Card title={vm.selectedCategory.settingKey}>
                                <p className="text-muted">{vm.selectedCategory.description}</p>
                                <NeoGrid.Grid<ISystemSettingValue> items={vm.selectedCategory.values} keyProperty="systemSettingValueId" isStriped showHover>
                                    {(val) => (
                                        <NeoGrid.Row>
                                            <NeoGrid.Column label="Key">{val.key}</NeoGrid.Column>
                                            <NeoGrid.Column label="Value">
                                                {vm.editingValue?.systemSettingValueId === val.systemSettingValueId ? (
                                                    <input
                                                        className="form-control form-control-sm"
                                                        type="text"
                                                        value={vm.editingValue.value}
                                                        onChange={(e) => { vm.editingValue!.value = e.target.value; }}
                                                        onKeyDown={(e) => { if (e.key === 'Enter') vm.saveValue(); if (e.key === 'Escape') vm.cancelEditValue(); }}
                                                        onBlur={() => vm.saveValue()}
                                                        autoFocus
                                                    />
                                                ) : (
                                                    <span>{val.value}</span>
                                                )}
                                            </NeoGrid.Column>
                                            <NeoGrid.ButtonColumn label="Actions" width={80}>
                                                {vm.editingValue?.systemSettingValueId !== val.systemSettingValueId && (
                                                    <Neo.Button size="sm" variant="primary" onClick={() => vm.startEditValue(val)}>
                                                        <i className="fa fa-edit" />
                                                    </Neo.Button>
                                                )}
                                            </NeoGrid.ButtonColumn>
                                        </NeoGrid.Row>
                                    )}
                                </NeoGrid.Grid>
                            </Neo.Card>
                        )}
                    </Neo.GridLayout>
                </Neo.Card>

                {vm.editCategory && (
                    <Neo.Modal
                        title="Add Category"
                        show={!!vm.editCategory}
                        onClose={() => vm.onCancelCategory()}
                        buttons={[{ text: "Save", onClick: () => vm.saveCategory(), disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <Neo.FormGroup bind={vm.editCategory.meta.settingKey} />
                        <Neo.FormGroup bind={vm.editCategory.meta.description} />
                    </Neo.Modal>
                )}

                {vm.deleteConfirmKey && (
                    <Neo.Modal
                        title="Delete Category"
                        show={!!vm.deleteConfirmKey}
                        onClose={() => vm.cancelDelete()}
                        buttons={[{ text: "Delete", onClick: () => vm.confirmDeleteCategory(), variant: "danger" }]}
                        showCancelButton>
                        <p>Are you sure you want to delete category <strong>{vm.deleteConfirmKey}</strong> and all its values?</p>
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
