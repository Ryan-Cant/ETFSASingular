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
                            <div className="list-group list-group-flush">
                                {vm.settings.map(setting => (
                                    <div
                                        key={setting.settingKey}
                                        className={`list-group-item list-group-item-action d-flex justify-content-between align-items-center ${vm.selectedCategory?.settingKey === setting.settingKey ? 'active' : ''}`}
                                        style={{ cursor: 'pointer' }}
                                        onClick={() => vm.selectCategory(setting)}>
                                        <div>
                                            <strong>{setting.settingKey}</strong>
                                            <br />
                                            <small>{setting.description}</small>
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
                                    <div className="list-group-item text-muted text-center">No categories found.</div>
                                )}
                            </div>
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
                                                    <Neo.Button size="sm" variant="info" onClick={() => vm.startEditValue(val)}>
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
                        <div>
                            <Neo.FormGroup bind={vm.editCategory.meta.settingKey} />
                            <Neo.FormGroup bind={vm.editCategory.meta.description} />
                        </div>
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
