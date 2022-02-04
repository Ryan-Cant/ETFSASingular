import { Attributes, LookupBase, NeoModel } from '@singularsystems/neo-core';
import { FicaStatus } from '../Enums/FicaStatus';

@NeoModel
export default class InvestorFicaStatusLookup extends LookupBase {

    public investorID: number = 0;

    @Attributes.Integer()
    public identityStatus: number = 0;

    @Attributes.Integer()
    public addressStatus: number = 0;

    @Attributes.Integer()
    public taxStatus: number = 0;

    @Attributes.Integer()
    public bankDetailsStatus: number = 0;

    @Attributes.Integer()
    public thirdPartyBankDetailsCount: number = 0;

    @Attributes.Integer()
    public thirdPartyBankDetailsStatus: number = 0;

    public get checkBankDetailsThirdPartyStatus() {
        if (this.thirdPartyBankDetailsCount === 0) {
            return null;
        }
        return this.thirdPartyBankDetailsCount
    }

    // Client only properties / methods
}