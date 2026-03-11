import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { observable, runInAction } from 'mobx';
import { AppService, Types } from '../../Services/AppService';
import AdminTypes from '../AdminTypes';
import { IMaintenanceEntityConfig } from './MaintenanceEntityConfig';
import { IMaintenanceApiClient } from './MaintenanceApiClient';
import SearchCriteriaModel from '../Models/SearchCriteriaModel';

@NeoModel
export default class MaintenanceCrudVM extends Views.ViewModelBase {

    public items: Array<Record<string, unknown>> = [];
    public editItem: Record<string, unknown> | null = null;
    public isNew: boolean = false;
    public deleteConfirmItem: Record<string, unknown> | null = null;
    public searchCriteria = new SearchCriteriaModel();

    public entityConfig: IMaintenanceEntityConfig;

    private maintenanceApiClient: IMaintenanceApiClient;

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
    ) {
        super(taskRunner);
        this.maintenanceApiClient = AppService.get(AdminTypes.ApiClients.MaintenanceApiClient);
        this.entityConfig = { slug: '', displayName: '', idField: '', columns: [], fields: [] };
    }

    public setConfig(config: IMaintenanceEntityConfig) {
        this.entityConfig = config;
    }

    public async loadData() {
        await this.taskRunner.run(async () => {
            const response = await this.maintenanceApiClient.lookup(this.entityConfig.slug);
            runInAction(() => {
                this.items = response.data;
            });
        });
    }

    public get filteredItems(): Array<Record<string, unknown>> {
        if (!this.searchCriteria.searchTerm) {
            return this.items;
        }
        const search = this.searchCriteria.searchTerm.toLowerCase();
        return this.items.filter((item) => {
            return this.entityConfig.columns.some(col => {
                const val = item[col.key];
                return val != null && String(val).toLowerCase().includes(search);
            });
        });
    }

    public onAddClick() {
        this.isNew = true;
        this.editItem = observable({});
    }

    public onEditClick(item: Record<string, unknown>) {
        this.isNew = false;
        this.editItem = observable({ ...item });
    }

    public onDeleteClick(item: Record<string, unknown>) {
        this.deleteConfirmItem = item;
    }

    public async save() {
        await this.taskRunner.run(async () => {
            await this.maintenanceApiClient.save(this.entityConfig.slug, this.editItem!);
            runInAction(() => {
                this.editItem = null;
            });
            this.notifications.addSuccess(this.entityConfig.displayName, "Saved successfully.");
            await this.loadData();
        });
    }

    public async confirmDelete() {
        if (!this.deleteConfirmItem) {
            return;
        }
        const id = this.deleteConfirmItem[this.entityConfig.idField] as number;
        await this.taskRunner.run(async () => {
            await this.maintenanceApiClient.remove(this.entityConfig.slug, id);
            runInAction(() => {
                this.deleteConfirmItem = null;
            });
            this.notifications.addSuccess(this.entityConfig.displayName, "Deleted successfully.");
            await this.loadData();
        });
    }

    public cancelDelete() {
        this.deleteConfirmItem = null;
    }
}
