import { Attributes, ModelBase, NeoModel } from '@singularsystems/neo-core';

@NeoModel
export default class NumberModel extends ModelBase {

    @Attributes.Integer()
    public basic: number = 12345;

    @Attributes.Float()
    public basicFloat: number = 12345;

    @Attributes.Integer()
    public normal: number = 10;

    @Attributes.Nullable()
    @Attributes.Integer()
    public nullable: number | null = null;

    @Attributes.Integer()
    public quantity: number = 0;

    @Attributes.Float()
    public price: number = 0;

    @Attributes.Float()
    public discount: number = 0.4;

    @Attributes.Float()
    public round: number = 0;

    public autoRound: boolean = true;

    public currency: string = "R";

    @Attributes.Float()
    public readOnly: number = 9999999.99;

}