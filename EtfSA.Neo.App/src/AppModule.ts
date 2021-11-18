import { AppServices, Security } from '@singularsystems/neo-core';
import Types from './AppTypes';

import Axios from 'axios';
import AuthorisationService from './App/Services/AuthorisationService';
import HeaderTokenAuthService from './App/Services/AuthenticationService';
import { AppConfig } from './Models/AppConfig';
import { AppDataService } from './App/Services/AppDataService';
import { RouteService } from './App/Services/RouteService';
import AppLayout from './App/Services/AppLayout';
import Slider, { Range } from 'rc-slider';
import 'rc-slider/assets/index.css';
import { SketchPicker } from 'react-color';
import SecurityApiClient from './ApiClients/SecurityApiClient';
import { EtfSAErrorHandler } from './App/Components/EtfSAErrorHandler';
import InvestorApiClient from './ApiClients/InvestorApiClient';
import PortfolioApiClient from './ApiClients/PortfolioApiClient';
import DocumentApiClient from './ApiClients/DocumentApiClient';
import PoliticalSensitivityApiClient from './ApiClients/PoliticalSensitivityApiClient';
import ProvinceApiClient from './ApiClients/ProvinceApiClient';
import BankApiClient from './ApiClients/BankApiClient';
import BankAccountTypeApiClient from './ApiClients/BankAccountTypeApiClient';
import CountryApiClient from './ApiClients/CountryApiClient';

const appModule = new AppServices.Module("App", container => {

    // Config
    container.bind(Types.Config).to(AppConfig).inSingletonScope();

    // Security
    container.bind(Types.Neo.Security.AuthenticationService).to(HeaderTokenAuthService).inSingletonScope();
    container.bind(Types.Neo.Security.AuthorisationService).to(AuthorisationService).inSingletonScope();
    container.bind(Types.Neo.Security.SecurityService).to(Security.SecurityService).inSingletonScope();

    // Api clients
    container.bind(Types.Neo.Axios).toConstantValue(Axios);
    container.bind(Types.ApiClients.InvestorApiClient).to(InvestorApiClient).inSingletonScope();
    container.bind(Types.ApiClients.SecurityApiClient).to(SecurityApiClient).inSingletonScope();
    container.bind(Types.ApiClients.PortfolioApiClient).to(PortfolioApiClient).inSingletonScope();
    container.bind(Types.ApiClients.DocumentApiClient).to(DocumentApiClient).inSingletonScope();
    container.bind(Types.ApiClients.PoliticalSensitivityApiClient).to(PoliticalSensitivityApiClient).inSingletonScope();
    container.bind(Types.ApiClients.ProvinceApiClient).to(ProvinceApiClient).inSingletonScope();
    container.bind(Types.ApiClients.BankApiClient).to(BankApiClient).inSingletonScope();
    container.bind(Types.ApiClients.BankAccountTypeApiClient).to(BankAccountTypeApiClient).inSingletonScope();
    container.bind(Types.ApiClients.CountryApiClient).to(CountryApiClient).inSingletonScope();

    // Services
    container.bind(Types.Services.AppDataCache).to(AppDataService).inSingletonScope();
    container.bind(Types.Services.AppLayout).to(AppLayout).inSingletonScope();
    container.bind(Types.Services.RouteService).to(RouteService).inSingletonScope();

    // Components
    container.bind(Types.Neo.Components.Slider).toConstantValue(Slider);
    container.bind(Types.Neo.Components.Range).toConstantValue(Range);
    container.bind(Types.Neo.Components.SketchPicker).toConstantValue(SketchPicker);
    container.bind(Types.Neo.UI.ErrorHandler).to(EtfSAErrorHandler).inSingletonScope();

});

const appTestModule = new AppServices.Module("App", container => {

});

export { appModule, appTestModule };