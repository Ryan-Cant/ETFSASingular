import { EnumHelper } from "@singularsystems/neo-core";

export enum OtpType {
    Email = 1,
    CellNo = 2,
    Both = 3
}

EnumHelper.decorateEnum(OtpType, e => {
    e.describe(OtpType.Email, "Email", "Email");
    e.describe(OtpType.CellNo, "Cell No", "Cell No");
    e.describe(OtpType.Both, "Both", "Email and Cell No");
});