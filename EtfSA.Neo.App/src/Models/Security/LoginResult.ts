import { Attributes, LookupBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export class TokenInfo extends LookupBase {

    public authToken: string = "";

    @Attributes.Date()
    public expiryDate!: Date;

    // Client only properties / methods
}

@NeoModel
export default class LoginResult extends LookupBase {

    @Attributes.ChildObject(TokenInfo)
    public tokenInfo!: TokenInfo;

    public userID: number = 0;

    public userName: string = "";

    public fullName: string = "";

    public administrator: boolean = false;

    @Attributes.Date()
    @Rules.Required()
    public passwordChangeDate: Date | null = null;

    public emailAddress: string = "";

    public firstTimeLogin: boolean = false;

    public investorID: number = 0;

    // Client only properties / methods
}