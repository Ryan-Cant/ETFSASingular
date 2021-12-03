import { Attributes, List, LookupBase, NeoModel, Rules } from '@singularsystems/neo-core';
import GraphDataCriteria from './GraphDataCriteria';

@NeoModel
export class GraphData extends LookupBase {

    @Attributes.ChildObject(GraphDataCriteria)
    public criteria: GraphDataCriteria | null = null;

    public totals = new List(TimeValue);

    public instruments = new List(InstrumentSeries);

    // Client only properties / methods
}

@NeoModel
export class TimeValue extends LookupBase {

    @Rules.Required()
    @Attributes.Date()
    public valueDate: Date | null = null;

    @Attributes.Float()
    public price: number = 0;

    @Attributes.Float()
    public value: number = 0;

    // Client only properties / methods
}

@NeoModel
export class InstrumentSeries extends LookupBase {

    public instrumentCode: string = "";

    public values = new List(TimeValue);

    // Client only properties / methods
}