import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid, Views } from '@singularsystems/neo-react';
import UsersVM from './UsersVM';
import { IUserDto } from '../../ApiClients/UserManagementApiClient';

class UsersViewParams {}

@observer
export default class UsersView extends Views.ViewBase<UsersVM, UsersViewParams> {

    public static params = new UsersViewParams();

    constructor(props: unknown) {
        super("Users", UsersVM, props);
    }

    protected viewParamsUpdated() {}

    public render() {
        const vm = this.viewModel;

        return (
            <div className="users-view container py-4">

                {/* HEADER CARD */}
                <Neo.Card
                    title="User Management"
                    icon="fa-users"
                    className="shadow-sm"
                    headerElements={
                        <Neo.Button
                            variant="success"
                            size="sm"
                            onClick={() => vm.onAddClick()}
                        >
                            <i className="fa fa-plus me-2" />
                            Add User
                        </Neo.Button>
                    }
                >

                    {/* SEARCH */}
                    <div className="mb-4">
                        <Neo.FormGroup
                            bind={vm.searchCriteria.meta.searchTerm}
                            placeholder="🔍 Search by name, email..."
                            suppressLabel
                        />
                    </div>

                    {/* GRID */}
                    <NeoGrid.Grid<IUserDto>
                        items={vm.filteredUsers}
                        keyProperty="userId"
                        isStriped
                        showHover
                        className="rounded overflow-hidden"
                    >
                        {(user) => (
                            <NeoGrid.Row>

                                <NeoGrid.Column label="User Name">
                                    <strong>{user.userName}</strong>
                                </NeoGrid.Column>

                                <NeoGrid.Column label="Full Name">
                                    {user.fullName}
                                </NeoGrid.Column>

                                <NeoGrid.Column label="Email" hideBelow="md">
                                    <span className="text-muted">{user.emailAddress}</span>
                                </NeoGrid.Column>

                                <NeoGrid.Column label="Status" width={100} alignment="center">
                                    <Neo.Badge
                                        variant={user.isActive ? 'success' : 'secondary'}
                                        className="px-3 py-2"
                                    >
                                        {user.isActive ? 'Active' : 'Inactive'}
                                    </Neo.Badge>
                                </NeoGrid.Column>

                                <NeoGrid.ButtonColumn label="Actions" width={140}>
                                    <div className="d-flex gap-2 justify-content-center">
                                        <Neo.Button
                                            size="sm"
                                            variant="primary"
                                            onClick={() => vm.onEditClick(user)}
                                        >
                                            <i className="fa fa-edit" />
                                        </Neo.Button>

                                        <Neo.Button
                                            size="sm"
                                            variant="danger"
                                            onClick={() => vm.onDeleteClick(user)}
                                        >
                                            <i className="fa fa-trash" />
                                        </Neo.Button>
                                    </div>
                                </NeoGrid.ButtonColumn>

                            </NeoGrid.Row>
                        )}
                    </NeoGrid.Grid>
                </Neo.Card>

                {/* EDIT MODAL */}
                {vm.editUser && (
                    <Neo.Modal
                        title={vm.isNew ? 'Add User' : 'Edit User'}
                        show={!!vm.editUser}
                        onClose={() => (vm.editUser = null)}
                        size="sm"
                        buttons={[
                            {
                                text: "Save",
                                onClick: () => vm.save(),
                                disabled: vm.taskRunner.isBusy,
                            },
                        ]}
                        showCancelButton
                    >
                        <div className="d-flex flex-column gap-3">

                            <Neo.FormGroup bind={vm.editUser.meta.userName} />
                            <Neo.FormGroup bind={vm.editUser.meta.email} />
                            <Neo.FormGroup bind={vm.editUser.meta.fullName} />

                            {/* CHECKBOXES */}
                            <div className="d-flex gap-4 mt-2">
                                <Neo.Checkbox bind={vm.editUser.meta.isActive} label="Active" />
                                <Neo.Checkbox bind={vm.editUser.meta.administrator} label="Administrator" />
                            </div>

                            {/* GROUPS */}
                            {vm.groups.length > 0 && (
                                <div className="mt-3">
                                    <label className="form-label fw-semibold mb-2">
                                        Security Groups
                                    </label>

                                    <div className="border rounded p-3 bg-light">
                                        {vm.groups.map(group => (
                                            <div className="form-check mb-2" key={group.securityGroupId}>
                                                <input
                                                    className="form-check-input"
                                                    type="checkbox"
                                                    checked={vm.editUser!.securityGroupIds.includes(group.securityGroupId)}
                                                    onChange={() => vm.toggleGroup(group.securityGroupId)}
                                                    id={`group-${group.securityGroupId}`}
                                                />
                                                <label
                                                    className="form-check-label"
                                                    htmlFor={`group-${group.securityGroupId}`}
                                                >
                                                    {group.groupName}
                                                </label>
                                            </div>
                                        ))}
                                    </div>
                                </div>
                            )}
                        </div>
                    </Neo.Modal>
                )}

                {/* DELETE MODAL */}
                {vm.deleteConfirmUser && (
                    <Neo.Modal
                        title="Delete User"
                        show={!!vm.deleteConfirmUser}
                        onClose={() => vm.cancelDelete()}
                        buttons={[
                            {
                                text: "Delete",
                                onClick: () => vm.confirmDelete(),
                                variant: "danger",
                                disabled: vm.taskRunner.isBusy,
                            },
                        ]}
                        showCancelButton
                    >
                        <p className="mb-0">
                            Are you sure you want to delete{" "}
                            <strong>{vm.deleteConfirmUser.userName}</strong>?
                        </p>
                    </Neo.Modal>
                )}
            </div>
        );
    }
}