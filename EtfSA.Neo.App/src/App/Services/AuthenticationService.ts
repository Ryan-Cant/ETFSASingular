import { UserManager, User, UserManagerSettings } from 'oidc-client';
import { Security, NeoModel } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import { AppService, Types } from './AppService';

@injectable()
@NeoModel
export class OidcAuthService extends Security.OidcAuthService {

    constructor(axios = AppService.get(Types.Neo.Axios), config = AppService.get(Types.Config)) {
        super(
            new UserManager(config.userManagerSettings),
            axios)
            // OidcAuthService.loadUserSync(config.userManagerSettings));
    }

    private static loadUserSync(settings: UserManagerSettings) {
        const userString = sessionStorage.getItem(`oidc.user:${settings.authority}:${settings.client_id}`);
        return userString ? new User(JSON.parse(userString)) : undefined;
    }
}