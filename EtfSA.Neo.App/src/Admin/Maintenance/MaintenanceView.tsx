import React from 'react';
import { observer } from 'mobx-react';
import { Neo, Views } from '@singularsystems/neo-react';
import MaintenanceCrudView from './MaintenanceCrudView';
import MaintenanceVM from './MaintenanceVM';

@observer
export default class MaintenanceView extends Views.ViewBase<MaintenanceVM> {

  constructor(props: unknown) {
    super("Maintenance", MaintenanceVM, props);
  }

  public render() {
    const vm = this.viewModel;
    return (
      <div className="maintenance-view">
        <Neo.Card title="Maintenance" icon="fa-cogs">
          <div className="row">
            <div className="col-md-3">
              <Neo.Card title="Entities">
                <div className="list-group list-group-flush">
                  {vm.entityList.map(entity => (
                    <button
                      key={entity.slug}
                      className={`list-group-item list-group-item-action ${vm.selectedSlug === entity.slug ? 'active' : ''}`}
                      onClick={() => vm.selectEntity(entity.slug)}>
                      {entity.displayName}
                    </button>
                  ))}
                </div>
              </Neo.Card>
            </div>
            <div className="col-md-9">
              {vm.selectedConfig && (
                <MaintenanceCrudView config={vm.selectedConfig} key={vm.selectedSlug} />
              )}
            </div>
          </div>
        </Neo.Card>
      </div>
    );
  }
}
