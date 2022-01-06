import { AppServices } from '@singularsystems/neo-core';
import { NeoReactTypes } from '@singularsystems/neo-react';
import { AppConfig } from './Models/AppConfig';
import { AppDataService } from './Services/AppDataService';
import { RouteService } from './Services/RouteService';
import AppLayout from './Services/AppLayout';
import { ISecurityApiClient } from './ApiClients/SecurityApiClient';
import HeaderTokenAuthService from './Services/AuthenticationService';
import { IPortfolioApiClient } from './ApiClients/PortfolioApiClient';
import { IInvestorApiClient } from './ApiClients/InvestorApiClient';
import { IInvestorQueryApiClient } from './ApiClients/InvestorQueryApiClient';
import { IDocumentApiClient } from './ApiClients/DocumentApiClient';
import { IPoliticalSensitivityApiClient } from './ApiClients/PoliticalSensitivityApiClient';
import { IProvinceApiClient } from './ApiClients/ProvinceApiClient';
import { IBankApiClient } from './ApiClients/BankApiClient';
import { IBankAccountTypeApiClient } from './ApiClients/BankAccountTypeApiClient';
import { ICountryApiClient } from './ApiClients/CountryApiClient';
import CurrentInvestorService from './Services/CurrentInvestorService';
import { ICatalogueApiClient } from './ApiClients/CatalogueApiClient';
import OldSiteIntegration from './Services/OldSiteIntegration';

const Types = {
    ApiClients: {
        SecurityApiClient: new AppServices.ServiceIdentifier<ISecurityApiClient>("SecurityApiClient"),
        InvestorApiClient: new AppServices.ServiceIdentifier<IInvestorApiClient>("InvestorApiClient"),
        InvestorQueryApiClient: new AppServices.ServiceIdentifier<IInvestorQueryApiClient>("InvestorQueryApiClient"),
        PortfolioApiClient: new AppServices.ServiceIdentifier<IPortfolioApiClient>("PortfolioApiClient"),
        DocumentApiClient: new AppServices.ServiceIdentifier<IDocumentApiClient>("DocumentApiClient"),
        PoliticalSensitivityApiClient: new AppServices.ServiceIdentifier<IPoliticalSensitivityApiClient>("PoliticalSensitivityApiClient"),
        ProvinceApiClient: new AppServices.ServiceIdentifier<IProvinceApiClient>("ProvinceApiClient"),
        BankApiClient: new AppServices.ServiceIdentifier<IBankApiClient>("BankApiClient"),
        BankAccountTypeApiClient: new AppServices.ServiceIdentifier<IBankAccountTypeApiClient>("BankAccountTypeApiClient"),
        CountryApiClient: new AppServices.ServiceIdentifier<ICountryApiClient>("CountryApiClient"),
        CatalogueApiClient: new AppServices.ServiceIdentifier<ICatalogueApiClient>("CatalogueApiClient"),
    },
    Services: {
        AppAuthenticationService: AppServices.NeoTypes.Security.AuthenticationService.asType<HeaderTokenAuthService>(),
        AppDataCache: new AppServices.ServiceIdentifier<AppDataService>("Services.AppDataCache"),
        AppLayout: new AppServices.ServiceIdentifier<AppLayout>("Services.AppLayout"),
        RouteService: new AppServices.ServiceIdentifier<RouteService>("Services.RouteService"),
        CurrentInvestorService: new AppServices.ServiceIdentifier<CurrentInvestorService>("Services.CurrentInvestorService"),
        OldSiteIntegration: new AppServices.ServiceIdentifier<OldSiteIntegration>("Services.OldSiteIntegration")
    },
    Config: AppServices.NeoTypes.Config.ConfigModel.asType<AppConfig>(),
    Neo: NeoReactTypes,
};

export default Types;