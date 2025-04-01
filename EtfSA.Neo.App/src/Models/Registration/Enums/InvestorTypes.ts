import { EnumHelper } from "@singularsystems/neo-core";

export enum InvestorTypes {
    Individual = 1,
    // Minor = 2,
    LegalEntity = 3,
    // Trust = 4,
    Club_Association_Stokvel = 5,
    // ClosedCorporation = 6,
}

EnumHelper.decorateEnum(InvestorTypes, decorator => {
    decorator.describe(InvestorTypes.LegalEntity, "Legal Entity");
    decorator.describe(InvestorTypes.Club_Association_Stokvel, "Club / Association / Stokvel");
    // decorator.describe(InvestorTypes.ClosedCorporation, "Closed Corporation");
});