import { AppServices } from '@singularsystems/neo-core';
import { NeoReactTypes } from '@singularsystems/neo-react';
import { IEtfSAApiClient } from './ApiClients/EtfSAApiClient';
import { AppConfig } from './Models/AppConfig';
import { AppDataService } from './App/Services/AppDataService';
import { RouteService } from './App/Services/RouteService';
import AppLayout from './App/Services/AppLayout';
import { ISecurityApiClient } from './ApiClients/SecurityApiClient';
import HeaderTokenAuthService from './App/Services/AuthenticationService';

const Types = {
    ApiClients: {
        EtfSAApiClient: new AppServices.ServiceIdentifier<IEtfSAApiClient>("ApiClient.EtfSAApiClient"),
        SecurityApiClient: new AppServices.ServiceIdentifier<ISecurityApiClient>("SecurityApiClient"),
    },
    Services: {
        AppAuthenticationService: AppServices.NeoTypes.Security.AuthenticationService.asType<HeaderTokenAuthService>(),
        AppDataCache: new AppServices.ServiceIdentifier<AppDataService>("Services.AppDataCache"),
        AppLayout: new AppServices.ServiceIdentifier<AppLayout>("Services.AppLayout"),
        RouteService: new AppServices.ServiceIdentifier<RouteService>("Services.RouteService"),
    },
    Config: AppServices.NeoTypes.Config.ConfigModel.asType<AppConfig>(),
    Neo: NeoReactTypes,
};

export default Types;