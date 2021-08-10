import { AppServices, Security } from '@singularsystems/neo-core'
import { injectable } from 'inversify';
import { UserManagerSettings } from 'oidc-client';

/** 
 * this enum stores the json property names of the apis that will be found in config.json
 * the names are stored in this enum so that they can be re-used throughout the app and will only need to be changed once if the name of an api changes
 */
export enum ApiNames {
    ETServer = "ET.Api.Neo",
}

export class ApiConfig {
    private baseUrl: string = "";
    private apiUrl: string = "";

    public get BasePath(): string { return this.baseUrl; }
    public get ApiPath(): string { return this.apiUrl; }


    constructor(private baseUrlTemplate: string, private apiPath: string) {
        const domain = window.location.hostname;
        const subdomain = domain.split('.')[0];

        this.baseUrl = this.baseUrlTemplate.replace("{domain}", domain);
        this.baseUrl = this.baseUrl.replace("{subdomain}", subdomain);

        this.apiUrl = `${this.baseUrl}${this.apiPath}`;
    }
}

@injectable()
export class AppConfig extends AppServices.ConfigModel {

    public userManagerSettings!: UserManagerSettings;
    public apiPath: string = "";
    private identityServer = { client_id: "", url: "" };
    private apis: { [key: string]: { baseUrl: string, apiPath: string } } = {};

    // this property will be populated with the api configurations found in config.json
    private apiConfigs: { [key: string]: ApiConfig } = {};


    /**
     * Transforms property values loaded from config.json
     */
    public initialise() {
        this.apiPath = this.apiPath.replace("{domain}", window.location.hostname);
        this.identityServer.url = this.identityServer.url.replace("{domain}", window.location.hostname);

        this.loadUserManagerSettings();
    }

    private loadUserManagerSettings() {
        this.userManagerSettings = {
            client_id: this.identityServer.client_id,
            redirect_uri: window.location.origin + '/OidcLoginRedirect',
            response_type: 'code',
            scope: "openid profile api1",
            authority: this.identityServer.url,
            silent_redirect_uri: window.location.origin + '/OidcSilentLoginRedirect',
            monitorSession: false,
            metadata: Security.OidcAuthService.createIdentityServerMetadata(this.identityServer.url)
        }
    }

     /* 
    * check if the api name listed in the 'ApiNames' enum exists
    * if it does exist, just return the record, or throw an error
    */
         public GetApiConfig(apiName: ApiNames): ApiConfig {
            if (this.apiConfigs.hasOwnProperty(apiName.toString())) {
                return this.apiConfigs[apiName];
            } else {
                throw new Error(`API Configuration '${apiName}' could not be found`);
            }
        }
}