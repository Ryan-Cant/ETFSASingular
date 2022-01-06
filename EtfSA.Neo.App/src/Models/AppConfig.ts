import { AppServices } from '@singularsystems/neo-core'
import { injectable } from 'inversify';

@injectable()
export class AppConfig extends AppServices.ConfigModel {

    public apiPath: string = "";

    public oldSitePath: string = "";
    
    /**
     * Transforms property values loaded from config.json
     */
    public initialise() {
        this.baseUrl = "/etfsa_neo_app";
    }
}