import { AppServices } from '@singularsystems/neo-core';
import { NeoReactTypes } from '@singularsystems/neo-react';
import { AppConfig } from './Models/AppConfig';
import { AppDataService } from './App/Services/AppDataService';
import { RouteService } from './App/Services/RouteService';
import AppLayout from './App/Services/AppLayout';
import { ISecurityApiClient } from './ApiClients/SecurityApiClient';
import HeaderTokenAuthService from './App/Services/AuthenticationService';
import { IPortfolioApiClient } from './ApiClients/PortfolioApiClient';
import { IInvestorApiClient } from './ApiClients/InvestorApiClient';
import { IDocumentApiClient } from './ApiClients/DocumentApiClient';
import { IPoliticalSensitivityApiClient } from './ApiClients/PoliticalSensitivityApiClient';
import { IProvinceApiClient } from './ApiClients/ProvinceApiClient';
import { IBankApiClient } from './ApiClients/BankApiClient';
import { IBankAccountTypeApiClient } from './ApiClients/BankAccountTypeApiClient';
import { ICountryApiClient } from './ApiClients/CountryApiClient';

const Types = {
    ApiClients: {
        SecurityApiClient: new AppServices.ServiceIdentifier<ISecurityApiClient>("SecurityApiClient"),
        InvestorApiClient: new AppServices.ServiceIdentifier<IInvestorApiClient>("InvestorApiClient"),
        PortfolioApiClient: new AppServices.ServiceIdentifier<IPortfolioApiClient>("PortfolioApiClient"),
        DocumentApiClient: new AppServices.ServiceIdentifier<IDocumentApiClient>("DocumentApiClient"),
        PoliticalSensitivityApiClient: new AppServices.ServiceIdentifier<IPoliticalSensitivityApiClient>("PoliticalSensitivityApiClient"),
        ProvinceApiClient: new AppServices.ServiceIdentifier<IProvinceApiClient>("ProvinceApiClient"),
        BankApiClient: new AppServices.ServiceIdentifier<IBankApiClient>("BankApiClient"),
        BankAccountTypeApiClient: new AppServices.ServiceIdentifier<IBankAccountTypeApiClient>("BankAccountTypeApiClient"),
        CountryApiClient: new AppServices.ServiceIdentifier<ICountryApiClient>("CountryApiClient"),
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