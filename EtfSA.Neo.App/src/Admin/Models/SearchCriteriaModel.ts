import { Attributes, ModelBase, NeoModel } from '@singularsystems/neo-core';

@NeoModel
export default class SearchCriteriaModel extends ModelBase {

    @Attributes.Display("Search")
    public searchTerm: string = "";
}
