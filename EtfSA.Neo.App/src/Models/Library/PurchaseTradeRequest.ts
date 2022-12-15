import { Attributes, ModelBase, Rules } from "@singularsystems/neo-core";
import { Required } from "@singularsystems/neo-core/dist/Validation/Decorators";

export class PurchaseTradeRequestBase extends ModelBase {
    public portfolioTypeID: number = 0;

    @Attributes.Integer()
    @Rules.Required()
    public sourceOfFundsID: number = 0

    public sourceOfFundsAdditionalInfo: string = ""

}