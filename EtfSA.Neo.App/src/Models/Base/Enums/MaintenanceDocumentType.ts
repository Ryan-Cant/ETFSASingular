import { EnumHelper } from '@singularsystems/neo-core';

export enum MaintenanceDocumentType {
    NormalMandate =	1,
    TaxFreeMandate = 2,
    TermsAndConditions = 3,
    PrivacyPolicy = 4,
    RetirementAnnuityMandate = 5,
    DebitOrderAuthority = 6,
    InvestmentAdviceMandate = 7
}

EnumHelper.decorateEnum(MaintenanceDocumentType, decorator => {
    decorator.describe(MaintenanceDocumentType.NormalMandate, "Normal Mandate");
    decorator.describe(MaintenanceDocumentType.TaxFreeMandate, "Tax Free Mandate");
    decorator.describe(MaintenanceDocumentType.TermsAndConditions, "Terms & Conditions");
    decorator.describe(MaintenanceDocumentType.PrivacyPolicy, "Privacy Policy");
    decorator.describe(MaintenanceDocumentType.RetirementAnnuityMandate, "Retirement Annuity Mandate");
    decorator.describe(MaintenanceDocumentType.DebitOrderAuthority, "Debit Order Authority");
    decorator.describe(MaintenanceDocumentType.InvestmentAdviceMandate, "Investment Advice Mandate");
});