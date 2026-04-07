import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import SecurityGroupsVM from './SecurityGroupsVM';
import { ISecurityGroupDto } from '../../ApiClients/UserManagementApiClient';

class SecurityGroupsViewParams { }

@observer
export default class SecurityGroupsView extends Views.ViewBase<SecurityGroupsVM, SecurityGroupsViewParams> {

    public static params = new SecurityGroupsViewParams();

    constructor(props: unknown) {
        super("Security Groups", SecurityGroupsVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="security-groups-view">
                <Neo.Card title="Security Groups" icon="fa-shield-alt"
                    headerElements={
                        <Neo.Button variant="success" size="sm" onClick={() => vm.onAddClick()}>
                            <i className="fa fa-plus me-1" /> Add Group
                        </Neo.Button>
                    }>

                    <div className="mb-3">
                        <Neo.FormGroup bind={vm.searchCriteria.meta.searchTerm} placeholder="Search groups..." suppressLabel />
                    </div>

                    <NeoGrid.Grid<ISecurityGroupDto> items={vm.filteredGroups} keyProperty="securityGroupId" isStriped showHover>
                        {(group) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column label="Group Name">{group.groupName}</NeoGrid.Column>
                                <NeoGrid.Column label="Description" hideBelow="md">{group.description || '-'}</NeoGrid.Column>
                                <NeoGrid.Column label="# Roles" width={80} alignment="center">{vm.getRoleCount(group)}</NeoGrid.Column>
                                <NeoGrid.Column label="# Users" width={80} alignment="center">{vm.getUserCount(group)}</NeoGrid.Column>
                                <NeoGrid.ButtonColumn label="Actions" width={100}>
                                    <Neo.Button size="sm" variant="info" onClick={() => vm.onEditClick(group)} className="me-1">
                                        <i className="fa fa-edit" />
                                    </Neo.Button>
                                    <Neo.Button size="sm" variant="danger" onClick={() => vm.onDeleteClick(group)}>
                                        <i className="fa fa-trash" />
                                    </Neo.Button>
                                </NeoGrid.ButtonColumn>
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {vm.editGroup && (
                    <Neo.Modal
                        title={vm.isNew ? 'Add Security Group' : 'Edit Security Group'}
                        show={!!vm.editGroup}
                        onClose={() => vm.editGroup = null}
                        buttons={[{ text: "Save", onClick: () => vm.save(), disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <div>
                            <Neo.FormGroup bind={vm.editGroup.meta.groupName} />
                            <Neo.FormGroup bind={vm.editGroup.meta.description} />

                            {vm.roles.length > 0 && (
                                <div className="mb-3">
                                    <label className="form-label">Roles</label>
                                    {vm.roles.map(role => (
                                        <div className="form-check" key={role.securityRoleId}>
                                            <input
                                                className="form-check-input"
                                                type="checkbox"
                                                checked={vm.editGroup!.roleIds.includes(role.securityRoleId)}
                                                onChange={() => vm.toggleRole(role.securityRoleId)}
                                                id={`role-${role.securityRoleId}`}
                                            />
                                            <label className="form-check-label" htmlFor={`role-${role.securityRoleId}`}>
                                                {role.roleName}{role.description ? ` — ${role.description}` : ''}
                                            </label>
                                        </div>
                                    ))}
                                </div>
                            )}
                        </div>
                    </Neo.Modal>
                )}

                {vm.deleteConfirmGroup && (
                    <Neo.Modal
                        title="Delete Security Group"
                        show={!!vm.deleteConfirmGroup}
                        onClose={() => vm.cancelDelete()}
                        buttons={[{ text: "Delete", onClick: () => vm.confirmDelete(), variant: "danger", disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <p>Are you sure you want to delete group <strong>{vm.deleteConfirmGroup.groupName}</strong>?</p>
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
