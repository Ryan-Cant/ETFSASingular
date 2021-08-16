import { Attributes, Misc, ModelBase, NeoModel, Rules, Validation } from '@singularsystems/neo-core';

@NeoModel
export default class User extends ModelBase {

    public userId: number = 0;

    public username: string = "";

    public password: string = "";

    public passwordExpiresText: string = "";

    public emailAddress: string = "";

    public createdBy: number = 0;

    public isAuthenticated: boolean = false;
}
