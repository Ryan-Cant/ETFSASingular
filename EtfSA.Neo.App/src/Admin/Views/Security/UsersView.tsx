import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import UsersVM from './UsersVM';
import { IUserDto } from '../../ApiClients/UserManagementApiClient';

class UsersViewParams { }

@observer
export default class UsersView extends Views.ViewBase<UsersVM, UsersViewParams> {

    public static params = new UsersViewParams();

    constructor(props: unknown) {
        super("Users", UsersVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        const vm = this.viewModel;

        return (
            <div className="users-view">
                <Neo.Card title="Users" icon="fa-users"
                    headerElements={
                        <Neo.Button variant="success" size="sm" onClick={() => vm.onAddClick()}>
                            <i className="fa fa-plus me-1" /> Add User
                        </Neo.Button>
                    }>

                    <div className="mb-3">
                        <Neo.FormGroup bind={vm.searchCriteria.meta.searchTerm} placeholder="Search users..." suppressLabel />
                    </div>

                    <NeoGrid.Grid<IUserDto> items={vm.filteredUsers} keyProperty="userId" isStriped showHover>
                        {(user) => (
                            <NeoGrid.Row>
                                <NeoGrid.Column label="User Name">{user.userName}</NeoGrid.Column>
                                <NeoGrid.Column label="Email" hideBelow="md">{user.emailAddress}</NeoGrid.Column>
                                <NeoGrid.Column label="Full Name">{user.fullName}</NeoGrid.Column>
                                <NeoGrid.Column label="Active" width={80} alignment="center">
                                    <Neo.Badge variant={user.isActive ? 'success' : 'secondary'}>{user.isActive ? 'Yes' : 'No'}</Neo.Badge>
                                </NeoGrid.Column>
                                <NeoGrid.ButtonColumn label="Actions" width={120}>
                                    <Neo.Button size="sm" variant="primary" onClick={() => vm.onEditClick(user)} className="me-1">
                                        <i className="fa fa-edit" />
                                    </Neo.Button>
                                    <Neo.Button size="sm" variant="danger" onClick={() => vm.onDeleteClick(user)}>
                                        <i className="fa fa-trash" />
                                    </Neo.Button>
                                </NeoGrid.ButtonColumn>
                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {vm.editUser && (
                    <Neo.Modal
                        title={vm.isNew ? 'Add User' : 'Edit User'}
                        show={!!vm.editUser}
                        onClose={() => vm.editUser = null}
                        buttons={[{ text: "Save", onClick: () => vm.save(), disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <Neo.FormGroup bind={vm.editUser.meta.userName} />
                        <Neo.FormGroup bind={vm.editUser.meta.email} />
                        <Neo.FormGroup bind={vm.editUser.meta.fullName} />

                        <div className="d-flex gap-3 mb-3">
                            <Neo.Checkbox bind={vm.editUser.meta.isActive} label="Active" />
                            <Neo.Checkbox bind={vm.editUser.meta.administrator} label="Administrator" />
                        </div>

                        {vm.groups.length > 0 && (
                            <div className="mb-3">
                                <label className="form-label fw-bold">Security Groups</label>
                                {vm.groups.map(group => (
                                    <div className="form-check" key={group.securityGroupId}>
                                        <input
                                            className="form-check-input"
                                            type="checkbox"
                                            checked={vm.editUser!.securityGroupIds.includes(group.securityGroupId)}
                                            onChange={() => vm.toggleGroup(group.securityGroupId)}
                                            id={`group-${group.securityGroupId}`}
                                        />
                                        <label className="form-check-label" htmlFor={`group-${group.securityGroupId}`}>
                                            {group.groupName}
                                        </label>
                                    </div>
                                ))}
                            </div>
                        )}
                    </Neo.Modal>
                )}

                {vm.deleteConfirmUser && (
                    <Neo.Modal
                        title="Delete User"
                        show={!!vm.deleteConfirmUser}
                        onClose={() => vm.cancelDelete()}
                        buttons={[{ text: "Delete", onClick: () => vm.confirmDelete(), variant: "danger", disabled: vm.taskRunner.isBusy }]}
                        showCancelButton>
                        <p>Are you sure you want to delete user <strong>{vm.deleteConfirmUser.userName}</strong>?</p>
                    </Neo.Modal>
                )}
            </div>
        );
    }
}
