export interface IMaintenanceField {
    key: string;
    label: string;
    type: 'text' | 'number' | 'boolean' | 'date';
    required?: boolean;
    maxLength?: number;
    readOnly?: boolean;
}

export interface IMaintenanceColumn {
    key: string;
    label: string;
    type?: 'text' | 'number' | 'boolean' | 'date' | 'currency';
    width?: string;
}

export interface IMaintenanceEntityConfig {
    slug: string;
    displayName: string;
    idField: string;
    columns: IMaintenanceColumn[];
    fields: IMaintenanceField[];
    sortField?: string;
}
