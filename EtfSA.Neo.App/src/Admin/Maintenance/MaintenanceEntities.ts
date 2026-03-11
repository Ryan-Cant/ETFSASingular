import { IMaintenanceEntityConfig } from './MaintenanceEntityConfig';

export const maintenanceEntities: IMaintenanceEntityConfig[] = [
  // --- Financial ---
  {
    slug: 'bank',
    displayName: 'Banks',
    idField: 'bankId',
    columns: [
      { key: 'bankId', label: 'ID', type: 'number', width: '80px' },
      { key: 'bankName', label: 'Bank Name' },
      { key: 'defaultBranchCode', label: 'Branch Code' },
    ],
    fields: [
      { key: 'bankName', label: 'Bank Name', type: 'text', required: true, maxLength: 50 },
      { key: 'defaultBranchCode', label: 'Default Branch Code', type: 'text', required: true, maxLength: 30 },
    ],
  },
  {
    slug: 'bank-branch',
    displayName: 'Bank Branches',
    idField: 'bankBranchId',
    columns: [
      { key: 'bankBranchId', label: 'ID', type: 'number', width: '80px' },
      { key: 'branchCode', label: 'Branch Code' },
      { key: 'branchName', label: 'Branch Name' },
    ],
    fields: [
      { key: 'bankId', label: 'Bank ID', type: 'number', required: true },
      { key: 'branchCode', label: 'Branch Code', type: 'text', required: true, maxLength: 30 },
      { key: 'branchName', label: 'Branch Name', type: 'text', maxLength: 100 },
    ],
  },
  {
    slug: 'bank-account-type',
    displayName: 'Bank Account Types',
    idField: 'bankAccountTypeId',
    columns: [
      { key: 'bankAccountTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'bankAccountTypeName', label: 'Account Type' },
      { key: 'globalBankAccountType', label: 'Global Type' },
    ],
    fields: [
      { key: 'bankAccountTypeName', label: 'Account Type Name', type: 'text', required: true, maxLength: 50 },
      { key: 'globalBankAccountType', label: 'Global Bank Account Type', type: 'text', maxLength: 50 },
    ],
  },
  // --- Instruments ---
  {
    slug: 'instrument',
    displayName: 'Instruments',
    idField: 'instrumentId',
    columns: [
      { key: 'instrumentId', label: 'ID', type: 'number', width: '80px' },
      { key: 'instrumentCode', label: 'Code' },
      { key: 'instrumentName', label: 'Name' },
      { key: 'buyPrice', label: 'Buy Price', type: 'currency' },
      { key: 'sellPrice', label: 'Sell Price', type: 'currency' },
      { key: 'isActive', label: 'Active', type: 'boolean' },
    ],
    fields: [
      { key: 'instrumentCode', label: 'Instrument Code', type: 'text', required: true, maxLength: 20 },
      { key: 'instrumentName', label: 'Instrument Name', type: 'text', required: true, maxLength: 100 },
      { key: 'buyPrice', label: 'Buy Price', type: 'number' },
      { key: 'sellPrice', label: 'Sell Price', type: 'number' },
      { key: 'moneyMarketInd', label: 'Money Market', type: 'boolean' },
      { key: 'isActive', label: 'Active', type: 'boolean' },
      { key: 'assetClassId', label: 'Asset Class ID', type: 'number' },
      { key: 'instrumentTypeId', label: 'Instrument Type ID', type: 'number' },
      { key: 'instrumentProviderId', label: 'Provider ID', type: 'number' },
      { key: 'investableTypeId', label: 'Investable Type ID', type: 'number' },
    ],
  },
  {
    slug: 'instrument-type',
    displayName: 'Instrument Types',
    idField: 'instrumentTypeId',
    columns: [
      { key: 'instrumentTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'instrumentTypeName', label: 'Instrument Type' },
    ],
    fields: [
      { key: 'instrumentTypeName', label: 'Instrument Type Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  {
    slug: 'instrument-provider',
    displayName: 'Instrument Providers',
    idField: 'instrumentProviderId',
    columns: [
      { key: 'instrumentProviderId', label: 'ID', type: 'number', width: '80px' },
      { key: 'instrumentProviderName', label: 'Provider Name' },
      { key: 'isActive', label: 'Active', type: 'boolean' },
    ],
    fields: [
      { key: 'instrumentProviderName', label: 'Provider Name', type: 'text', required: true, maxLength: 250 },
      { key: 'isActive', label: 'Active', type: 'boolean' },
    ],
  },
  {
    slug: 'instrument-risk-rating',
    displayName: 'Instrument Risk Ratings',
    idField: 'instrumentRiskRatingId',
    columns: [
      { key: 'instrumentRiskRatingId', label: 'ID', type: 'number', width: '80px' },
      { key: 'riskRating', label: 'Risk Rating', type: 'number' },
      { key: 'description', label: 'Description' },
    ],
    fields: [
      { key: 'riskRating', label: 'Risk Rating', type: 'number', required: true },
      { key: 'description', label: 'Description', type: 'text', maxLength: 255 },
    ],
  },
  {
    slug: 'instrument-portfolio-type',
    displayName: 'Instrument Portfolio Types',
    idField: 'instrumentPortfolioTypeId',
    columns: [
      { key: 'instrumentPortfolioTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'instrumentId', label: 'Instrument ID', type: 'number' },
      { key: 'portfolioTypeId', label: 'Portfolio Type ID', type: 'number' },
    ],
    fields: [
      { key: 'instrumentId', label: 'Instrument ID', type: 'number', required: true },
      { key: 'portfolioTypeId', label: 'Portfolio Type ID', type: 'number', required: true },
    ],
  },
  {
    slug: 'model-portfolio-instrument',
    displayName: 'Model Portfolio Instruments',
    idField: 'modelPortfolioInstrumentId',
    columns: [
      { key: 'modelPortfolioInstrumentId', label: 'ID', type: 'number', width: '80px' },
      { key: 'instrumentCode', label: 'Instrument Code' },
    ],
    fields: [
      { key: 'instrumentId', label: 'Instrument ID', type: 'number' },
      { key: 'instrumentCode', label: 'Instrument Code', type: 'text', required: true, maxLength: 12 },
    ],
  },
  {
    slug: 'market-price',
    displayName: 'Market Prices',
    idField: 'marketPriceId',
    columns: [
      { key: 'marketPriceId', label: 'ID', type: 'number', width: '80px' },
      { key: 'instrumentId', label: 'Instrument ID', type: 'number' },
      { key: 'priceDate', label: 'Price Date', type: 'date' },
      { key: 'price', label: 'Price', type: 'currency' },
    ],
    fields: [
      { key: 'instrumentId', label: 'Instrument ID', type: 'number', required: true },
      { key: 'priceDate', label: 'Price Date', type: 'date', required: true },
      { key: 'price', label: 'Price', type: 'number', required: true },
    ],
  },
  {
    slug: 'asset-class',
    displayName: 'Asset Classes',
    idField: 'assetClassId',
    columns: [
      { key: 'assetClassId', label: 'ID', type: 'number', width: '80px' },
      { key: 'assetClassName', label: 'Asset Class' },
      { key: 'description', label: 'Description' },
      { key: 'isActive', label: 'Active', type: 'boolean' },
    ],
    fields: [
      { key: 'assetClassName', label: 'Asset Class Name', type: 'text', required: true, maxLength: 50 },
      { key: 'description', label: 'Description', type: 'text', maxLength: 255 },
      { key: 'isActive', label: 'Active', type: 'boolean' },
    ],
  },
  {
    slug: 'investable-type',
    displayName: 'Investable Types',
    idField: 'investableTypeId',
    columns: [
      { key: 'investableTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'investableTypeName', label: 'Investable Type' },
    ],
    fields: [
      { key: 'investableTypeName', label: 'Investable Type Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  // --- Investors ---
  {
    slug: 'investor-type',
    displayName: 'Investor Types',
    idField: 'investorTypeId',
    columns: [
      { key: 'investorTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'investorTypeName', label: 'Investor Type' },
    ],
    fields: [
      { key: 'investorTypeName', label: 'Investor Type Name', type: 'text', required: true, maxLength: 50 },
      { key: 'workflowId', label: 'Workflow ID', type: 'number' },
    ],
  },
  {
    slug: 'investor-status',
    displayName: 'Investor Statuses',
    idField: 'investorStatusId',
    columns: [
      { key: 'investorStatusId', label: 'ID', type: 'number', width: '80px' },
      { key: 'investorStatusName', label: 'Status' },
    ],
    fields: [
      { key: 'investorStatusName', label: 'Status Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  {
    slug: 'investor-source',
    displayName: 'Investor Sources',
    idField: 'investorSourceId',
    columns: [
      { key: 'investorSourceId', label: 'ID', type: 'number', width: '80px' },
      { key: 'investorSourceName', label: 'Source' },
    ],
    fields: [
      { key: 'investorSourceName', label: 'Source Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  {
    slug: 'investor-fica-status',
    displayName: 'Investor FICA Statuses',
    idField: 'investorFicaStatusId',
    columns: [
      { key: 'investorFicaStatusId', label: 'ID', type: 'number', width: '80px' },
      { key: 'investorFicaStatusName', label: 'FICA Status' },
    ],
    fields: [
      { key: 'investorFicaStatusName', label: 'FICA Status Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  {
    slug: 'investor-history-status',
    displayName: 'Investor History Statuses',
    idField: 'investorHistoryStatusId',
    columns: [
      { key: 'investorHistoryStatusId', label: 'ID', type: 'number', width: '80px' },
      { key: 'description', label: 'Description' },
    ],
    fields: [
      { key: 'description', label: 'Description', type: 'text', required: true, maxLength: 100 },
    ],
  },
  // --- Portfolios & Trades ---
  {
    slug: 'portfolio-type',
    displayName: 'Portfolio Types',
    idField: 'portfolioTypeId',
    columns: [
      { key: 'portfolioTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'portfolioTypeName', label: 'Portfolio Type' },
      { key: 'taxFree', label: 'Tax Free', type: 'boolean' },
    ],
    fields: [
      { key: 'portfolioTypeName', label: 'Portfolio Type Name', type: 'text', required: true, maxLength: 100 },
      { key: 'taxFree', label: 'Tax Free', type: 'boolean' },
    ],
  },
  {
    slug: 'trade-type',
    displayName: 'Trade Types',
    idField: 'tradeTypeId',
    columns: [
      { key: 'tradeTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'tradeTypeName', label: 'Trade Type' },
    ],
    fields: [
      { key: 'tradeTypeName', label: 'Trade Type Name', type: 'text', required: true, maxLength: 100 },
    ],
  },
  {
    slug: 'payment-method',
    displayName: 'Payment Methods',
    idField: 'paymentMethodId',
    columns: [
      { key: 'paymentMethodId', label: 'ID', type: 'number', width: '80px' },
      { key: 'paymentMethodName', label: 'Payment Method' },
    ],
    fields: [
      { key: 'paymentMethodName', label: 'Payment Method Name', type: 'text', required: true, maxLength: 100 },
    ],
  },
  {
    slug: 'source-of-funds',
    displayName: 'Sources of Funds',
    idField: 'sourceOfFundsId',
    columns: [
      { key: 'sourceOfFundsId', label: 'ID', type: 'number', width: '80px' },
      { key: 'sourceOfFundsName', label: 'Source of Funds' },
    ],
    fields: [
      { key: 'sourceOfFundsName', label: 'Source of Funds Name', type: 'text', required: true, maxLength: 100 },
    ],
  },
  {
    slug: 'income-treatment',
    displayName: 'Income Treatments',
    idField: 'incomeTreatmentId',
    columns: [
      { key: 'incomeTreatmentId', label: 'ID', type: 'number', width: '80px' },
      { key: 'incomeTreatmentName', label: 'Income Treatment' },
    ],
    fields: [
      { key: 'incomeTreatmentName', label: 'Income Treatment Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  {
    slug: 'debit-order-frequency',
    displayName: 'Debit Order Frequencies',
    idField: 'debitOrderFrequencyId',
    columns: [
      { key: 'debitOrderFrequencyId', label: 'ID', type: 'number', width: '80px' },
      { key: 'debitOrderFrequencyName', label: 'Frequency' },
    ],
    fields: [
      { key: 'debitOrderFrequencyName', label: 'Frequency Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  {
    slug: 'strategy',
    displayName: 'Strategies',
    idField: 'strategyId',
    columns: [
      { key: 'strategyId', label: 'ID', type: 'number', width: '80px' },
      { key: 'strategyName', label: 'Strategy' },
    ],
    fields: [
      { key: 'strategyName', label: 'Strategy Name', type: 'text', required: true, maxLength: 100 },
    ],
  },
  // --- Geography ---
  {
    slug: 'country',
    displayName: 'Countries',
    idField: 'countryId',
    columns: [
      { key: 'countryId', label: 'ID', type: 'number', width: '80px' },
      { key: 'countryName', label: 'Country' },
      { key: 'countryCode', label: 'Code' },
    ],
    fields: [
      { key: 'countryName', label: 'Country Name', type: 'text', required: true, maxLength: 100 },
      { key: 'countryCode', label: 'Country Code', type: 'text', required: true, maxLength: 3 },
    ],
  },
  {
    slug: 'province',
    displayName: 'Provinces',
    idField: 'provinceId',
    columns: [
      { key: 'provinceId', label: 'ID', type: 'number', width: '80px' },
      { key: 'provinceName', label: 'Province' },
      { key: 'countryId', label: 'Country ID', type: 'number' },
    ],
    fields: [
      { key: 'provinceName', label: 'Province Name', type: 'text', required: true, maxLength: 100 },
      { key: 'countryId', label: 'Country ID', type: 'number', required: true },
    ],
  },
  {
    slug: 'region',
    displayName: 'Regions',
    idField: 'regionId',
    columns: [
      { key: 'regionId', label: 'ID', type: 'number', width: '80px' },
      { key: 'regionName', label: 'Region' },
    ],
    fields: [
      { key: 'regionName', label: 'Region Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  // --- Communication ---
  {
    slug: 'communication-type',
    displayName: 'Communication Types',
    idField: 'communicationTypeId',
    columns: [
      { key: 'communicationTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'communicationTypeName', label: 'Communication Type' },
    ],
    fields: [
      { key: 'communicationTypeName', label: 'Type Name', type: 'text', required: true, maxLength: 50 },
      { key: 'emailTemplate', label: 'Email Template', type: 'text', maxLength: 4000 },
      { key: 'smsTemplate', label: 'SMS Template', type: 'text', maxLength: 160 },
    ],
  },
  {
    slug: 'communication-preference-type',
    displayName: 'Communication Preference Types',
    idField: 'communicationPreferenceTypeId',
    columns: [
      { key: 'communicationPreferenceTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'communicationPreferenceTypeName', label: 'Preference Type' },
    ],
    fields: [
      { key: 'communicationPreferenceTypeName', label: 'Preference Type Name', type: 'text', required: true, maxLength: 50 },
    ],
  },
  {
    slug: 'allowed-communication-preference-type',
    displayName: 'Allowed Comm. Preference Types',
    idField: 'allowedCommunicationPreferenceTypeId',
    columns: [
      { key: 'allowedCommunicationPreferenceTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'communicationTypeId', label: 'Comm. Type ID', type: 'number' },
      { key: 'communicationPreferenceTypeId', label: 'Pref. Type ID', type: 'number' },
    ],
    fields: [
      { key: 'communicationTypeId', label: 'Communication Type ID', type: 'number' },
      { key: 'communicationPreferenceTypeId', label: 'Preference Type ID', type: 'number' },
    ],
  },
  {
    slug: 'language',
    displayName: 'Languages',
    idField: 'languageId',
    columns: [
      { key: 'languageId', label: 'ID', type: 'number', width: '80px' },
      { key: 'languageName', label: 'Language' },
      { key: 'cultureCode', label: 'Culture Code' },
    ],
    fields: [
      { key: 'languageName', label: 'Language Name', type: 'text', required: true, maxLength: 30 },
      { key: 'cultureCode', label: 'Culture Code', type: 'text', required: true, maxLength: 5 },
    ],
  },
  // --- Documents ---
  {
    slug: 'document-type',
    displayName: 'Document Types',
    idField: 'documentTypeId',
    columns: [
      { key: 'documentTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'documentTypeName', label: 'Document Type' },
      { key: 'bankingDocumentInd', label: 'Banking', type: 'boolean' },
    ],
    fields: [
      { key: 'documentTypeName', label: 'Document Type Name', type: 'text', required: true, maxLength: 100 },
      { key: 'bankingDocumentInd', label: 'Banking Document', type: 'boolean' },
    ],
  },
  {
    slug: 'document-rejection-reason',
    displayName: 'Document Rejection Reasons',
    idField: 'documentRejectionReasonId',
    columns: [
      { key: 'documentRejectionReasonId', label: 'ID', type: 'number', width: '80px' },
      { key: 'reason', label: 'Reason' },
    ],
    fields: [
      { key: 'reason', label: 'Reason', type: 'text', required: true, maxLength: 255 },
    ],
  },
  {
    slug: 'maintenance-doc-type',
    displayName: 'Maintenance Doc Types',
    idField: 'maintenanceDocTypeId',
    columns: [
      { key: 'maintenanceDocTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'maintenanceDocumentTypeName', label: 'Type Name' },
      { key: 'isPublic', label: 'Public', type: 'boolean' },
    ],
    fields: [
      { key: 'maintenanceDocumentTypeName', label: 'Type Name', type: 'text', required: true, maxLength: 50 },
      { key: 'isPublic', label: 'Is Public', type: 'boolean' },
    ],
  },
  {
    slug: 'maintenance-document',
    displayName: 'Maintenance Documents',
    idField: 'maintenanceDocumentId',
    columns: [
      { key: 'maintenanceDocumentId', label: 'ID', type: 'number', width: '80px' },
      { key: 'documentName', label: 'Document Name' },
      { key: 'maintenanceDocTypeId', label: 'Doc Type ID', type: 'number' },
    ],
    fields: [
      { key: 'documentName', label: 'Document Name', type: 'text', maxLength: 255 },
      { key: 'maintenanceDocTypeId', label: 'Doc Type ID', type: 'number', required: true },
    ],
  },
  // --- Call Centre & Support ---
  {
    slug: 'call-type',
    displayName: 'Call Types',
    idField: 'callTypeId',
    columns: [
      { key: 'callTypeId', label: 'ID', type: 'number', width: '80px' },
      { key: 'callTypeName', label: 'Call Type' },
    ],
    fields: [
      { key: 'callTypeName', label: 'Call Type Name', type: 'text', required: true, maxLength: 100 },
    ],
  },
  {
    slug: 'faq',
    displayName: 'FAQs',
    idField: 'faqId',
    columns: [
      { key: 'faqId', label: 'ID', type: 'number', width: '80px' },
      { key: 'question', label: 'Question' },
      { key: 'displayOrder', label: 'Order', type: 'number' },
      { key: 'isActive', label: 'Active', type: 'boolean' },
    ],
    fields: [
      { key: 'question', label: 'Question', type: 'text', required: true, maxLength: 500 },
      { key: 'answer', label: 'Answer', type: 'text', required: true, maxLength: 2000 },
      { key: 'displayOrder', label: 'Display Order', type: 'number' },
      { key: 'isActive', label: 'Active', type: 'boolean' },
    ],
  },
];
