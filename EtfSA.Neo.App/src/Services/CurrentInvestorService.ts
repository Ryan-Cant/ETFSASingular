import { Attributes, ModelBase, NeoModel } from '@singularsystems/neo-core';
import { injectable } from 'inversify';
import InvestorLookup from '../Models/Investors/InvestorLookup';
import { RegistrationState } from '../Models/Registration/Enums/RegistrationState';
import { AppService, Types } from './AppService';
import AccountInformationVM, { InfoPanelView } from '../Views/InformationPanel/AccountInformationVM';
import InvestorFicaStatusLookup from '../Models/Investors/InvestorFicaStatusLookup';

@injectable()
@NeoModel
export default class CurrentInvestorService extends ModelBase {

    constructor(private authenticationService = AppService.get(Types.Services.AppAuthenticationService),
        private investorQueryApiClient = AppService.get(Types.ApiClients.InvestorQueryApiClient)) {
        super();
    }

    private _investor: InvestorLookup | null = null;
    @Attributes.Observable(false)
    private investorPromise: Promise<any> | null = null;

    private _ficaStatuses: InvestorFicaStatusLookup | null = null;
    @Attributes.Observable(false)
    private ficaStatusPromise: Promise<any> | null = null;
    
    private _accountInformationVM: AccountInformationVM | null = null;

    /**
     * Returns the current investor. May return null, and fetch the investor.
     */
    public get investor(): InvestorLookup | null {

        const userInvestorId = this.authenticationService.user?.investorID;
        if (userInvestorId) {
            if (this._investor?.investorID !== userInvestorId) {
                this.fetchInvestor();
                return null;
            } else {
                return this._investor;
            }
        }
        return null;
    }

    public get ficaStatuses() {
        const userInvestorId = this.authenticationService.user?.investorID;
        if (userInvestorId) {
            if (this._ficaStatuses?.investorID !== userInvestorId) {
                this.fetchFicaInfo();
                return null;
            } else {
                return this._ficaStatuses;
            }
        }
        return null;
    }

    public clearFicaStatuses() {
        this._ficaStatuses = null;
    }

    public get mustCompleteRegistration() {
        return this._investor && this._investor.investorStatusID < RegistrationState.Mandate;
    }

    public get readyToInvest() {
        return this._investor && this._investor.investorStatusID === RegistrationState.AccountCreated;
    }

    public async getInvestorAsync() {
        const investor = this.investor;
        if (investor !== null) {
            return Promise.resolve(this._investor!);
        } else {
            await this.investorPromise;
            return this.investor!;
        }
    }

    public async getFicaStatusesAsync() {
        const ficaStatuses = this.ficaStatuses;
        if (ficaStatuses !== null) {
            return Promise.resolve(this._ficaStatuses);
        } else {
            await this.ficaStatusPromise;
            return this.ficaStatuses;
        }
    }

    public setInvestor(investor: InvestorLookup | null) {
        this._investor = investor;
    }

    public beginShowAccountInformationPanel(view?: InfoPanelView) {
        if (this.accountInformationVM === null) {
            throw Error("Investor is required");
        }
        this.accountInformationVM.showInfoPanel(view ?? null);
    }

    public toggleAccountInformationPanel() {
        if (this.accountInformationVM?.showAccountInformationPanel) {
            this.accountInformationVM.showAccountInformationPanel = false;
        } else {
            this.beginShowAccountInformationPanel();
        }
    }

    public get accountInformationVM() {
        const userInvestorId = this.authenticationService.user?.investorID;
        if (userInvestorId) {
            if (this._accountInformationVM?.investorId !== userInvestorId) {
                if (this._accountInformationVM !== null) {
                    this._accountInformationVM.dispose();
                }
                this._accountInformationVM = new AccountInformationVM(userInvestorId, this);
            }
            return this._accountInformationVM;
        } else {
            return null
        }
    }

    private async fetchInvestor() {
        if (!this.investorPromise) {
            this.investorPromise = this.investorQueryApiClient.getInvestorLookup();
            const result = await this.investorPromise;
    
            this._investor = InvestorLookup.fromJSObject<InvestorLookup>(result.data);
            this.investorPromise = null;
        }
        
        return this._investor;
    }

    private async fetchFicaInfo() {
        if (!this.ficaStatusPromise) {
            this.ficaStatusPromise = this.investorQueryApiClient.getFicaStatus();
            const result = await this.ficaStatusPromise;

            this._ficaStatuses = InvestorFicaStatusLookup.fromJSObject<InvestorFicaStatusLookup>(result.data);
            this.ficaStatusPromise = null;
        }
        
        return this._ficaStatuses;
    }
}