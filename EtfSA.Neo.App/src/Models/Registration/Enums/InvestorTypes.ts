import { EnumHelper } from "@singularsystems/neo-core";

export enum InvestorTypes {
    Individual = 1,
    Minor = 2,
    Company = 3,
    Club_Association_Stokvel = 5,
}

EnumHelper.decorateEnum(InvestorTypes, decorator => {
    decorator.describe(InvestorTypes.Company, "Legal Entity");
    decorator.describe(InvestorTypes.Club_Association_Stokvel, "Club / Association / Stokvel");
});