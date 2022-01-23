import { NeoModel } from "@singularsystems/neo-core";
import { Views } from "@singularsystems/neo-react";
import { InfoPanelController } from "../../../App/Components/InfoPanel";
import InvestorLinkedPortfolioLookup from "../../../Models/Investors/InvestorLinkedPortfolioLookup";

@NeoModel
export default class InvestmentInfoVM extends Views.ViewModelBase {

    constructor(
        public portfolio: InvestorLinkedPortfolioLookup,
        private panelController: InfoPanelController) {
        super();
    }
}