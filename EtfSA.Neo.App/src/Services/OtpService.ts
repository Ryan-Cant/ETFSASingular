import { injectable } from "inversify";
import { AppService, Types } from "./AppService";

@injectable()
export default class OtpService {

    constructor(private securityApiClient = AppService.get(Types.ApiClients.SecurityApiClient)) {

    }

    /**
     * Sends an otp to the investor if necessary.
     * Returns the previous otp used if it is still valid, else null.
     */
    public async sendOtp(): Promise<string | null> {
        await this.securityApiClient.sendOtp();

        // For now the investor must always enter an otp.
        return null;
    }

    /**
     * Stores the otp for later use.
     */
    public storeValidOtp(otp: string) {

    }
}