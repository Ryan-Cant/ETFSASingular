import { List, LookupBase, NeoModel } from '@singularsystems/neo-core';
import AssetClass from './AssetClass';
import Region from './Region';

@NeoModel
export default class PortfolioCatalogue extends LookupBase {

    public assetClasses = new List(AssetClass);

    public regions = new List(Region);

    // Client only properties / methods
}