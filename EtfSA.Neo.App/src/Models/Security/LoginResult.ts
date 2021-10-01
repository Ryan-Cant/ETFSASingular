import { Attributes, DateUtils, ModelBase, NeoModel, Rules } from '@singularsystems/neo-core';

@NeoModel
export class TokenInfo extends ModelBase {

    public authToken: string = "";

    /**
     * Gets the no of seconds until the token expires.
     */
    @Attributes.Integer()
    public expiresIn: number = 0;

    // Client only properties / methods
    
    @Attributes.Date()
    public expiryDate!: Date;

    public refreshExpiryDate() {
        this.expiryDate = DateUtils.add(new Date(), { seconds: this.expiresIn });
    }
}

@NeoModel
export default class LoginResult extends ModelBase {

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