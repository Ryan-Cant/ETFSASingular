import { AppServices } from '@singularsystems/neo-core';
import { NeoReactTypes } from '@singularsystems/neo-react';
import { IEtfSAApiClient } from '../ApiClients/EtfSAApiClient';
import { AppConfig } from './Models/AppConfig';
import { AppDataService } from './Services/AppDataService';
import { RouteService } from './Services/RouteService';
import AppLayout from './Services/AppLayout';

const Types = {
    ApiClients: {
        EtfSAApiClient: new AppServices.ServiceIdentifier<IEtfSAApiClient>("ApiClient.EtfSAApiClient"),
    },
    Services: {
        AppDataCache: new AppServices.ServiceIdentifier<AppDataService>("Services.AppDataCache"),
        AppLayout: new AppServices.ServiceIdentifier<AppLayout>("Services.AppLayout"),
        RouteService: new AppServices.ServiceIdentifier<RouteService>("Services.RouteService"),
    },
    Config: AppServices.NeoTypes.Config.ConfigModel.asType<AppConfig>(),
    Neo: NeoReactTypes,
};

export default Types;