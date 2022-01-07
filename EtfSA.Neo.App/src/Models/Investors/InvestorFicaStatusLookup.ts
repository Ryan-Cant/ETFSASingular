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
    public pendingBankDetails: number = 0;

    @Attributes.Integer()
    public thirdPartyBankDetailsCount: number = 0;

    @Attributes.Integer()
    public pendingThirdPartyBankDetails: number = 0;

    // Client only properties / methods

    public get bankDetailsStatus() {
        // TODO: if there is a rejected document, should this return rejected?
        if (this.pendingBankDetails > 0) {
            return FicaStatus.Pending;
        } else {
            return FicaStatus.Approved;
        }
    }

    public get bankDetailsThirdPartyStatus() {
        if (this.thirdPartyBankDetailsCount === 0) {
            return null;
        } else {
            if (this.pendingThirdPartyBankDetails > 0) {
                return FicaStatus.Pending;
            } else {
                return FicaStatus.Approved;
            }
        }
    }
}