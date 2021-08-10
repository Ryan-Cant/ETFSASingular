import { AppService } from '../App/Services/AppService';
import { AppServices } from "@singularsystems/neo-core";
import AppTypes from '../App/AppTypes';

// Merge the shared type symbols with this module's type symbols
const Types = {
    ...AppTypes,
    ...{
        Security: {
            ApiClients: {
            },
            Services: {
            },
            ViewModels: {
            },
            Components: {
            }
        }
    }
}

export { AppService, Types }