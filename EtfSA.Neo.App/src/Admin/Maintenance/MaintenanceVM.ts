import { NeoModel } from '@singularsystems/neo-core';
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../Services/AppService';
import { IMaintenanceEntityConfig } from './MaintenanceEntityConfig';
import { maintenanceEntities } from './MaintenanceEntities';

@NeoModel
export default class MaintenanceVM extends Views.ViewModelBase {

  public selectedSlug: string = '';

  constructor(
    taskRunner = AppService.get(Types.Neo.TaskRunner),
  ) {
    super(taskRunner);
    if (maintenanceEntities.length > 0) {
      this.selectedSlug = maintenanceEntities[0].slug;
    }
  }

  public get entityList(): IMaintenanceEntityConfig[] {
    return maintenanceEntities;
  }

  public get selectedConfig(): IMaintenanceEntityConfig | undefined {
    return maintenanceEntities.find(e => e.slug === this.selectedSlug);
  }

  public selectEntity(slug: string) {
    this.selectedSlug = slug;
  }
}
