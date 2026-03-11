import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { runInAction } from 'mobx';
import { AppService, Types } from '../../../Services/AppService';
import AdminTypes from '../../AdminTypes';
import { ISystemSetting, ISystemSettingValue, ISystemApiClient } from '../../ApiClients/SystemApiClient';
import EditCategoryModel from '../../Models/EditCategoryModel';

export interface IEditValue {
    systemSettingValueId: number;
    key: string;
    value: string;
}

@NeoModel
export default class SystemSettingsVM extends Views.ViewModelBase {

    public settings: ISystemSetting[] = [];
    public selectedCategory: ISystemSetting | null = null;
    public editCategory: EditCategoryModel | null = null;
    public deleteConfirmKey: string | null = null;
    public editingValue: IEditValue | null = null;

    private apiClient: ISystemApiClient;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    ) {
        super(taskRunner);
        this.apiClient = AppService.get(AdminTypes.ApiClients.SystemApiClient);
    }

    public async initialise() {
        await this.loadSettings();
    }

    public async loadSettings() {
        await this.taskRunner.run(async () => {
            const response = await this.apiClient.getSettings();
            runInAction(() => {
                this.settings = response.data;
                if (this.selectedCategory) {
                    const updated = this.settings.find(s => s.settingKey === this.selectedCategory!.settingKey);
                    this.selectedCategory = updated || null;
                }
            });
        });
    }

    public selectCategory(setting: ISystemSetting) {
        this.selectedCategory = setting;
        this.editingValue = null;
    }

    // Category CRUD

    public onAddCategoryClick() {
        this.editCategory = new EditCategoryModel();
    }

    public onCancelCategory() {
        this.editCategory = null;
    }

    public async saveCategory() {
        if (!this.editCategory) return;
        await this.taskRunner.run(async () => {
            await this.apiClient.saveCategory({
                settingKey: this.editCategory!.settingKey,
                description: this.editCategory!.description,
            });
            runInAction(() => {
                this.editCategory = null;
            });
            this.notifications.addSuccess("System Settings", "Category saved.");
            await this.loadSettings();
        });
    }

    public onDeleteCategoryClick(settingKey: string) {
        this.deleteConfirmKey = settingKey;
    }

    public cancelDelete() {
        this.deleteConfirmKey = null;
    }

    public async confirmDeleteCategory() {
        if (!this.deleteConfirmKey) return;
        const key = this.deleteConfirmKey;
        await this.taskRunner.run(async () => {
            await this.apiClient.deleteCategory(key);
            runInAction(() => {
                this.deleteConfirmKey = null;
                if (this.selectedCategory?.settingKey === key) {
                    this.selectedCategory = null;
                }
            });
            this.notifications.addSuccess("System Settings", "Category deleted.");
            await this.loadSettings();
        });
    }

    // Value editing

    public startEditValue(val: ISystemSettingValue) {
        this.editingValue = {
            systemSettingValueId: val.systemSettingValueId,
            key: val.key,
            value: val.value,
        };
    }

    public cancelEditValue() {
        this.editingValue = null;
    }

    public async saveValue() {
        if (!this.editingValue || !this.selectedCategory) return;
        const settingKey = this.selectedCategory.settingKey;
        const { key, value } = this.editingValue;
        await this.taskRunner.run(async () => {
            await this.apiClient.saveSettingValue(settingKey, key, value);
            runInAction(() => {
                this.editingValue = null;
            });
            this.notifications.addSuccess("System Settings", "Value saved.");
            await this.loadSettings();
        });
    }
}
