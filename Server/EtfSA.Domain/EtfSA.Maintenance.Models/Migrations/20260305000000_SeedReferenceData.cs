using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace EtfSA.Maintenance.Models.Migrations
{
    [DbContext(typeof(MaintenanceDbContext))]
    [Migration("20260305000000_SeedReferenceData")]
    /// <inheritdoc />
    public partial class SeedReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [AssetClasses])
BEGIN
  SET IDENTITY_INSERT [AssetClasses] ON;
  INSERT INTO [AssetClasses] ([AssetClassId],[AssetClassName],[Description],[IsActive],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Commodity',NULL,1,0,'2026-03-05'),
  (2,'Currency',NULL,1,0,'2026-03-05'),
  (3,'Equity',NULL,1,0,'2026-03-05'),
  (4,'Interest Bearing',NULL,1,0,'2026-03-05'),
  (5,'Multi-Asset',NULL,1,0,'2026-03-05'),
  (6,'Property',NULL,1,0,'2026-03-05');
  SET IDENTITY_INSERT [AssetClasses] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [BankAccountTypes])
BEGIN
  SET IDENTITY_INSERT [BankAccountTypes] ON;
  INSERT INTO [BankAccountTypes] ([BankAccountTypeId],[BankAccountTypeName],[GlobalBankAccountType],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Current','Current',0,'2026-03-05'),
  (2,'Savings','Savings',0,'2026-03-05'),
  (4,'Transmission','Current',0,'2026-03-05'),
  (5,'Bond','Other',0,'2026-03-05'),
  (6,'Cheque','Current',0,'2026-03-05');
  SET IDENTITY_INSERT [BankAccountTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Banks])
BEGIN
  SET IDENTITY_INSERT [Banks] ON;
  INSERT INTO [Banks] ([BankId],[BankName],[DefaultBranchCode],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'ABSA Bank','632005',0,'2026-03-05'),
  (2,'Nedbank','198765',0,'2026-03-05'),
  (6,'FNB','250655',0,'2026-03-05'),
  (7,'Standard Bank','051001',0,'2026-03-05'),
  (8,'Capitec Bank','470010',0,'2026-03-05'),
  (12,'Investec Bank','580105',0,'2026-03-05'),
  (16,'Sasfin Bank','683000',0,'2026-03-05'),
  (17,'Grindrod Bank','584000',0,'2026-03-05'),
  (18,'Bidvest Bank','462005',0,'2026-03-05'),
  (19,'Discovery Bank','679000',0,'2026-03-05'),
  (27,'Tyme Bank','678910',0,'2026-03-05'),
  (28,'African Bank','430000',0,'2026-03-05'),
  (29,'Bank Zero Mutual Bank','888000',0,'2026-03-05'),
  (30,'Habib Overseas Bank','700045',0,'2026-03-05'),
  (31,'Postbank','460005',0,'2026-03-05'),
  (32,'Access Bank','410506',0,'2026-03-05'),
  (33,'RMB','261251',0,'2026-03-05');
  SET IDENTITY_INSERT [Banks] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [CallTypes])
BEGIN
  SET IDENTITY_INSERT [CallTypes] ON;
  INSERT INTO [CallTypes] ([CallTypeId],[CallTypeName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Registration issue',0,'2026-03-05'),
  (2,'Login issue',0,'2026-03-05'),
  (3,'FICA related query',0,'2026-03-05'),
  (4,'Cash query',0,'2026-03-05'),
  (5,'Trade (buy/sell) queries',0,'2026-03-05'),
  (6,'Statements/Reporting',0,'2026-03-05'),
  (7,'Changing details',0,'2026-03-05'),
  (8,'Source of funds',0,'2026-03-05'),
  (11,'Non-PEP confirmation',0,'2026-03-05');
  SET IDENTITY_INSERT [CallTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [CommunicationPreferenceTypes])
BEGIN
  SET IDENTITY_INSERT [CommunicationPreferenceTypes] ON;
  INSERT INTO [CommunicationPreferenceTypes] ([CommunicationPreferenceTypeId],[CommunicationPreferenceTypeName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Email',0,'2026-03-05'),
  (2,'SMS',0,'2026-03-05'),
  (3,'Both',0,'2026-03-05');
  SET IDENTITY_INSERT [CommunicationPreferenceTypes] OFF;
END
");

            // Templates omitted — email/SMS templates are managed in EmailService
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [CommunicationTypes])
BEGIN
  SET IDENTITY_INSERT [CommunicationTypes] ON;
  INSERT INTO [CommunicationTypes] ([CommunicationTypeId],[CommunicationTypeName],[EmailTemplate],[SmsTemplate],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'OTP',NULL,NULL,0,'2026-03-05'),
  (2,'Statement',NULL,NULL,0,'2026-03-05'),
  (3,'Trade Instruction Notification',NULL,NULL,0,'2026-03-05'),
  (4,'Cash Deposits/Withdrawals Notification',NULL,NULL,0,'2026-03-05'),
  (5,'Login Notification',NULL,NULL,0,'2026-03-05'),
  (6,'New User Activation',NULL,NULL,0,'2026-03-05'),
  (7,'User Already Exists',NULL,NULL,0,'2026-03-05'),
  (8,'Forgot Password',NULL,NULL,0,'2026-03-05'),
  (9,'FICA Successful',NULL,NULL,0,'2026-03-05'),
  (10,'FICA Failed',NULL,NULL,0,'2026-03-05'),
  (11,'Change OTP Preference',NULL,NULL,0,'2026-03-05'),
  (12,'OTP Preference Confirmation',NULL,NULL,0,'2026-03-05'),
  (13,'Trade Order Successful',NULL,NULL,0,'2026-03-05'),
  (14,'Recurring Trade Order Successful',NULL,NULL,0,'2026-03-05'),
  (15,'Change User Detail',NULL,NULL,0,'2026-03-05'),
  (16,'Change Password',NULL,NULL,0,'2026-03-05'),
  (17,'Change Phone Number',NULL,NULL,0,'2026-03-05'),
  (18,'First Phone Number',NULL,NULL,0,'2026-03-05'),
  (19,'Bank Detail Success',NULL,NULL,0,'2026-03-05'),
  (20,'Bank Detail Failed',NULL,NULL,0,'2026-03-05'),
  (21,'Trade Order Failed',NULL,NULL,0,'2026-03-05'),
  (22,'Trade Executed',NULL,NULL,0,'2026-03-05'),
  (23,'Login Notification (Account Locked)',NULL,NULL,0,'2026-03-05'),
  (24,'Monthly Statement',NULL,NULL,0,'2026-03-05'),
  (25,'Welcome Communication',NULL,NULL,0,'2026-03-05'),
  (26,'3rd Party Debit Order Authorised',NULL,NULL,0,'2026-03-05'),
  (27,'3rd Party Debit Order Rejected',NULL,NULL,0,'2026-03-05'),
  (28,'Third Party Bank Details dont exist at TAU/WP',NULL,NULL,0,'2026-03-05'),
  (29,'Forgot Username',NULL,NULL,0,'2026-03-05'),
  (30,'Switch Order Failed',NULL,NULL,0,'2026-03-05'),
  (31,'Recurring Trade Order Cancelled',NULL,NULL,0,'2026-03-05');
  SET IDENTITY_INSERT [CommunicationTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Countries])
BEGIN
  SET IDENTITY_INSERT [Countries] ON;
  INSERT INTO [Countries] ([CountryId],[CountryName],[CountryCode],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'South Africa','ZA',0,'2026-03-05'),
  (2,'USA','US',0,'2026-03-05'),
  (3,'China','CN',0,'2026-03-05'),
  (4,'Japan','JP',0,'2026-03-05'),
  (5,'Germany','DE',0,'2026-03-05'),
  (6,'Austria','AT',0,'2026-03-05'),
  (7,'Brazil','BR',0,'2026-03-05'),
  (8,'France','FR',0,'2026-03-05');
  SET IDENTITY_INSERT [Countries] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [DebitOrderFrequencies])
BEGIN
  SET IDENTITY_INSERT [DebitOrderFrequencies] ON;
  INSERT INTO [DebitOrderFrequencies] ([DebitOrderFrequencyId],[DebitOrderFrequencyName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Monthly',0,'2026-03-05');
  SET IDENTITY_INSERT [DebitOrderFrequencies] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [DocumentRejectionReasons])
BEGIN
  SET IDENTITY_INSERT [DocumentRejectionReasons] ON;
  INSERT INTO [DocumentRejectionReasons] ([DocumentRejectionReasonId],[Reason],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Document not clear',0,'2026-03-05'),
  (2,'Incorrect document uploaded',0,'2026-03-05'),
  (3,'ID number entered does not match ID document submitted',0,'2026-03-05'),
  (4,'Investor details not complete',0,'2026-03-05'),
  (5,'Address entered does not match Proof of Residence',0,'2026-03-05'),
  (10,'3rd Party Proof of Residence is older than 3 months',0,'2026-03-05'),
  (11,'Require both the front and back of your smart ID card. Please upload as one document',0,'2026-03-05'),
  (12,'Proof of Residence is older than 3 months',0,'2026-03-05'),
  (13,'Residential address not captured',0,'2026-03-05'),
  (14,'Proof of Guardianship is outstanding',0,'2026-03-05'),
  (15,'Document is not dated',0,'2026-03-05'),
  (17,'3rd Party ID copy is outstanding',0,'2026-03-05'),
  (18,'Tax number entered does not match Proof of Tax',0,'2026-03-05'),
  (19,'3rd Party Proof of Residence is outstanding',0,'2026-03-05'),
  (20,'First name entered does not match ID document.',0,'2026-03-05'),
  (21,'Surname entered does not match ID document.',0,'2026-03-05'),
  (22,'Bank details entered does not match Proof of Bank',0,'2026-03-05'),
  (23,'Proof of residence does not contain your address.',0,'2026-03-05'),
  (24,'Proof of Tax document does not contain the investor name',0,'2026-03-05');
  SET IDENTITY_INSERT [DocumentRejectionReasons] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [DocumentTypes])
BEGIN
  SET IDENTITY_INSERT [DocumentTypes] ON;
  INSERT INTO [DocumentTypes] ([DocumentTypeId],[DocumentTypeName],[BankingDocumentInd],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'ID',0,0,'2026-03-05'),
  (2,'Proof of Address',0,0,'2026-03-05'),
  (3,'Bank Statement',1,0,'2026-03-05'),
  (4,'Proof of Banking Details',1,0,'2026-03-05'),
  (5,'Tax Document',0,0,'2026-03-05'),
  (8,'Debit Order Authority',1,0,'2026-03-05'),
  (9,'3rd Party Debit Order Authority',1,0,'2026-03-05'),
  (10,'Investment Advice',0,0,'2026-03-05'),
  (11,'Tax Certificate',0,0,'2026-03-05'),
  (12,'Registration Document',0,0,'2026-03-05'),
  (13,'Trust Deed',0,0,'2026-03-05');
  SET IDENTITY_INSERT [DocumentTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [IncomeTreatments])
BEGIN
  SET IDENTITY_INSERT [IncomeTreatments] ON;
  INSERT INTO [IncomeTreatments] ([IncomeTreatmentId],[IncomeTreatmentName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Last paid a dividend in Q2 2018',0,'2026-03-05'),
  (2,'No dividends declared since listing on 1 June 2018',0,'2026-03-05'),
  (3,'Distributing - Quarterly',0,'2026-03-05'),
  (4,'Distributing - Semi-annually',0,'2026-03-05'),
  (5,'Accumulating',0,'2026-03-05'),
  (6,'N/A',0,'2026-03-05'),
  (7,'Distributing - Monthly',0,'2026-03-05');
  SET IDENTITY_INSERT [IncomeTreatments] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [InstrumentProviders])
BEGIN
  SET IDENTITY_INSERT [InstrumentProviders] ON;
  INSERT INTO [InstrumentProviders] ([InstrumentProviderId],[InstrumentProviderName],[ImageId],[IsActive],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'1nvest',NULL,1,0,'2026-03-05'),
  (2,'ABSA',NULL,1,0,'2026-03-05'),
  (3,'Ashburton',NULL,1,0,'2026-03-05'),
  (4,'Cloud',NULL,1,0,'2026-03-05'),
  (5,'CoreShares',NULL,1,0,'2026-03-05'),
  (6,'FirstRand',NULL,1,0,'2026-03-05'),
  (7,'etfSA',NULL,1,0,'2026-03-05'),
  (8,'Coronation',NULL,1,0,'2026-03-05'),
  (9,'Investec',NULL,1,0,'2026-03-05'),
  (10,'Satrix',NULL,1,0,'2026-03-05'),
  (11,'Sygnia',NULL,1,0,'2026-03-05'),
  (12,'Standard Bank',NULL,1,0,'2026-03-05');
  SET IDENTITY_INSERT [InstrumentProviders] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [InstrumentRiskRatings])
BEGIN
  SET IDENTITY_INSERT [InstrumentRiskRatings] ON;
  INSERT INTO [InstrumentRiskRatings] ([InstrumentRiskRatingId],[RiskRating],[Description],[ModifiedBy],[ModifiedOn]) VALUES
  (1,1,'Very Conservative',0,'2026-03-05'),
  (2,2,'Conservative',0,'2026-03-05'),
  (3,3,'Medium Risk',0,'2026-03-05'),
  (4,4,'Moderate to Aggressive',0,'2026-03-05'),
  (5,5,'Aggressive',0,'2026-03-05');
  SET IDENTITY_INSERT [InstrumentRiskRatings] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [InstrumentTypes])
BEGIN
  SET IDENTITY_INSERT [InstrumentTypes] ON;
  INSERT INTO [InstrumentTypes] ([InstrumentTypeId],[InstrumentTypeName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'ETF',0,'2026-03-05'),
  (2,'ETN',0,'2026-03-05'),
  (3,'Money Market',0,'2026-03-05'),
  (4,'AMETF',0,'2026-03-05');
  SET IDENTITY_INSERT [InstrumentTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [InvestableTypes])
BEGIN
  SET IDENTITY_INSERT [InvestableTypes] ON;
  INSERT INTO [InvestableTypes] ([InvestableTypeId],[InvestableTypeName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Instrument',0,'2026-03-05'),
  (2,'Model_Portfolio',0,'2026-03-05');
  SET IDENTITY_INSERT [InvestableTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [InvestorFicaStatuses])
BEGIN
  SET IDENTITY_INSERT [InvestorFicaStatuses] ON;
  INSERT INTO [InvestorFicaStatuses] ([InvestorFicaStatusId],[InvestorFicaStatusName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Not Sent',0,'2026-03-05'),
  (2,'Pending Approval',0,'2026-03-05'),
  (3,'Rejected',0,'2026-03-05'),
  (4,'Approved',0,'2026-03-05');
  SET IDENTITY_INSERT [InvestorFicaStatuses] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [InvestorStatuses])
BEGIN
  SET IDENTITY_INSERT [InvestorStatuses] ON;
  INSERT INTO [InvestorStatuses] ([InvestorStatusId],[InvestorStatusName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Email Confirmed',0,'2026-03-05'),
  (2,'Investor Type Selected',0,'2026-03-05'),
  (3,'ID Document Provided',0,'2026-03-05'),
  (4,'Political Sensitivity Selected',0,'2026-03-05'),
  (5,'Proof of Address Provided',0,'2026-03-05'),
  (6,'Bank Details Provided',0,'2026-03-05'),
  (7,'Tax Details Provided',0,'2026-03-05'),
  (8,'Mandates Signed',0,'2026-03-05'),
  (9,'Ready To Invest',0,'2026-03-05'),
  (10,'Political Sensitivity Confirmed',0,'2026-03-05');
  SET IDENTITY_INSERT [InvestorStatuses] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [InvestorTypes])
BEGIN
  SET IDENTITY_INSERT [InvestorTypes] ON;
  INSERT INTO [InvestorTypes] ([InvestorTypeId],[InvestorTypeName],[WorkflowId],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Individual',NULL,0,'2026-03-05'),
  (2,'Minor',NULL,0,'2026-03-05'),
  (3,'Company',NULL,0,'2026-03-05'),
  (4,'Trust',NULL,0,'2026-03-05'),
  (5,'Club_Association_Stokvel',NULL,0,'2026-03-05'),
  (6,'ClosedCorporation',NULL,0,'2026-03-05');
  SET IDENTITY_INSERT [InvestorTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Languages])
BEGIN
  SET IDENTITY_INSERT [Languages] ON;
  INSERT INTO [Languages] ([LanguageId],[LanguageName],[CultureCode],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'English','Eng',0,'2026-03-05'),
  (2,'Afrikaans','Afr',0,'2026-03-05'),
  (4,'isiXhosa','Xho',0,'2026-03-05'),
  (6,'isiZulu','Zul',0,'2026-03-05');
  SET IDENTITY_INSERT [Languages] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [MaintenanceDocTypes])
BEGIN
  SET IDENTITY_INSERT [MaintenanceDocTypes] ON;
  INSERT INTO [MaintenanceDocTypes] ([MaintenanceDocTypeId],[MaintenanceDocumentTypeName],[IsPublic],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Normal Mandate',0,0,'2026-03-05'),
  (2,'Tax Free Mandate',0,0,'2026-03-05'),
  (3,'Terms and Conditions',1,0,'2026-03-05'),
  (4,'Privacy Policy',1,0,'2026-03-05'),
  (5,'Retirement Annuity Mandate',0,0,'2026-03-05'),
  (6,'Debit Order Authority',0,0,'2026-03-05'),
  (7,'Investment Advice Mandate',0,0,'2026-03-05'),
  (8,'Third Party Debit Order Authority',0,0,'2026-03-05');
  SET IDENTITY_INSERT [MaintenanceDocTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [PaymentMethods])
BEGIN
  SET IDENTITY_INSERT [PaymentMethods] ON;
  INSERT INTO [PaymentMethods] ([PaymentMethodId],[PaymentMethodName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'EFT',0,'2026-03-05'),
  (2,'Direct Debit',0,'2026-03-05'),
  (3,'Recurring Debit',0,'2026-03-05');
  SET IDENTITY_INSERT [PaymentMethods] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [PortfolioTypes])
BEGIN
  SET IDENTITY_INSERT [PortfolioTypes] ON;
  INSERT INTO [PortfolioTypes] ([PortfolioTypeId],[PortfolioTypeName],[TaxFree],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Discretionary',0,0,'2026-03-05'),
  (3,'Tax Free',1,0,'2026-03-05');
  SET IDENTITY_INSERT [PortfolioTypes] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Regions])
BEGIN
  SET IDENTITY_INSERT [Regions] ON;
  INSERT INTO [Regions] ([RegionId],[RegionName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Local',0,'2026-03-05'),
  (2,'Global',0,'2026-03-05');
  SET IDENTITY_INSERT [Regions] OFF;
END
");

            // Row 48 ('Nonsense', IsOld=true) omitted
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [SourceOfFunds])
BEGIN
  SET IDENTITY_INSERT [SourceOfFunds] ON;
  INSERT INTO [SourceOfFunds] ([SourceOfFundsId],[SourceOfFundsName],[ModifiedBy],[ModifiedOn]) VALUES
  (43,'Salary',0,'2026-03-05'),
  (46,'Bonus',0,'2026-03-05'),
  (47,'Other',0,'2026-03-05');
  SET IDENTITY_INSERT [SourceOfFunds] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Strategies])
BEGIN
  SET IDENTITY_INSERT [Strategies] ON;
  INSERT INTO [Strategies] ([StrategyId],[StrategyName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Commodity',0,'2026-03-05'),
  (2,'Currency',0,'2026-03-05'),
  (3,'Factor/Strategy',0,'2026-03-05'),
  (4,'Market Cap',0,'2026-03-05'),
  (5,'Modified Market Cap',0,'2026-03-05'),
  (6,'Thematic',0,'2026-03-05');
  SET IDENTITY_INSERT [Strategies] OFF;
END
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [TradeTypes])
BEGIN
  SET IDENTITY_INSERT [TradeTypes] ON;
  INSERT INTO [TradeTypes] ([TradeTypeId],[TradeTypeName],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Purchase',0,'2026-03-05'),
  (2,'Withdrawal',0,'2026-03-05'),
  (3,'Switch',0,'2026-03-05');
  SET IDENTITY_INSERT [TradeTypes] OFF;
END
");

            // Provinces — FK to Countries; all SA provinces + International → CountryId 1
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Provinces])
BEGIN
  SET IDENTITY_INSERT [Provinces] ON;
  INSERT INTO [Provinces] ([ProvinceId],[ProvinceName],[CountryId],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'Eastern Cape',1,0,'2026-03-05'),
  (2,'Free State',1,0,'2026-03-05'),
  (3,'Gauteng',1,0,'2026-03-05'),
  (4,'Kwa-Zulu Natal',1,0,'2026-03-05'),
  (5,'Limpopo',1,0,'2026-03-05'),
  (6,'Mpumalanga',1,0,'2026-03-05'),
  (7,'Northern Cape',1,0,'2026-03-05'),
  (8,'North West',1,0,'2026-03-05'),
  (9,'Western Cape',1,0,'2026-03-05'),
  (10,'International',1,0,'2026-03-05');
  SET IDENTITY_INSERT [Provinces] OFF;
END
");

            // AllowedCommunicationPreferenceTypes — FK to CommunicationTypes + CommunicationPreferenceTypes
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [AllowedCommunicationPreferenceTypes])
BEGIN
  SET IDENTITY_INSERT [AllowedCommunicationPreferenceTypes] ON;
  INSERT INTO [AllowedCommunicationPreferenceTypes] ([AllowedCommunicationPreferenceTypeId],[CommunicationTypeId],[CommunicationPreferenceTypeId],[ModifiedBy],[ModifiedOn]) VALUES
  (1,1,1,0,'2026-03-05'),
  (2,1,2,0,'2026-03-05'),
  (3,2,2,0,'2026-03-05'),
  (4,3,1,0,'2026-03-05'),
  (5,3,2,0,'2026-03-05'),
  (6,3,3,0,'2026-03-05'),
  (7,4,1,0,'2026-03-05'),
  (8,4,2,0,'2026-03-05'),
  (9,4,3,0,'2026-03-05'),
  (10,5,1,0,'2026-03-05'),
  (11,5,2,0,'2026-03-05'),
  (12,5,3,0,'2026-03-05');
  SET IDENTITY_INSERT [AllowedCommunicationPreferenceTypes] OFF;
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [AllowedCommunicationPreferenceTypes] WHERE [AllowedCommunicationPreferenceTypeId] IN (1,2,3,4,5,6,7,8,9,10,11,12);");
            migrationBuilder.Sql("DELETE FROM [Provinces] WHERE [ProvinceId] IN (1,2,3,4,5,6,7,8,9,10);");
            migrationBuilder.Sql("DELETE FROM [TradeTypes] WHERE [TradeTypeId] IN (1,2,3);");
            migrationBuilder.Sql("DELETE FROM [Strategies] WHERE [StrategyId] IN (1,2,3,4,5,6);");
            migrationBuilder.Sql("DELETE FROM [SourceOfFunds] WHERE [SourceOfFundsId] IN (43,46,47);");
            migrationBuilder.Sql("DELETE FROM [Regions] WHERE [RegionId] IN (1,2);");
            migrationBuilder.Sql("DELETE FROM [PortfolioTypes] WHERE [PortfolioTypeId] IN (1,3);");
            migrationBuilder.Sql("DELETE FROM [PaymentMethods] WHERE [PaymentMethodId] IN (1,2,3);");
            migrationBuilder.Sql("DELETE FROM [MaintenanceDocTypes] WHERE [MaintenanceDocTypeId] IN (1,2,3,4,5,6,7,8);");
            migrationBuilder.Sql("DELETE FROM [Languages] WHERE [LanguageId] IN (1,2,4,6);");
            migrationBuilder.Sql("DELETE FROM [InvestorTypes] WHERE [InvestorTypeId] IN (1,2,3,4,5,6);");
            migrationBuilder.Sql("DELETE FROM [InvestorStatuses] WHERE [InvestorStatusId] IN (1,2,3,4,5,6,7,8,9,10);");
            migrationBuilder.Sql("DELETE FROM [InvestorFicaStatuses] WHERE [InvestorFicaStatusId] IN (1,2,3,4);");
            migrationBuilder.Sql("DELETE FROM [InvestableTypes] WHERE [InvestableTypeId] IN (1,2);");
            migrationBuilder.Sql("DELETE FROM [InstrumentTypes] WHERE [InstrumentTypeId] IN (1,2,3,4);");
            migrationBuilder.Sql("DELETE FROM [InstrumentRiskRatings] WHERE [InstrumentRiskRatingId] IN (1,2,3,4,5);");
            migrationBuilder.Sql("DELETE FROM [InstrumentProviders] WHERE [InstrumentProviderId] IN (1,2,3,4,5,6,7,8,9,10,11,12);");
            migrationBuilder.Sql("DELETE FROM [IncomeTreatments] WHERE [IncomeTreatmentId] IN (1,2,3,4,5,6,7);");
            migrationBuilder.Sql("DELETE FROM [DocumentTypes] WHERE [DocumentTypeId] IN (1,2,3,4,5,8,9,10,11,12,13);");
            migrationBuilder.Sql("DELETE FROM [DocumentRejectionReasons] WHERE [DocumentRejectionReasonId] IN (1,2,3,4,5,10,11,12,13,14,15,17,18,19,20,21,22,23,24);");
            migrationBuilder.Sql("DELETE FROM [DebitOrderFrequencies] WHERE [DebitOrderFrequencyId] = 1;");
            migrationBuilder.Sql("DELETE FROM [Countries] WHERE [CountryId] IN (1,2,3,4,5,6,7,8);");
            migrationBuilder.Sql("DELETE FROM [CommunicationTypes] WHERE [CommunicationTypeId] IN (1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31);");
            migrationBuilder.Sql("DELETE FROM [CommunicationPreferenceTypes] WHERE [CommunicationPreferenceTypeId] IN (1,2,3);");
            migrationBuilder.Sql("DELETE FROM [CallTypes] WHERE [CallTypeId] IN (1,2,3,4,5,6,7,8,11);");
            migrationBuilder.Sql("DELETE FROM [BankAccountTypes] WHERE [BankAccountTypeId] IN (1,2,4,5,6);");
            migrationBuilder.Sql("DELETE FROM [Banks] WHERE [BankId] IN (1,2,6,7,8,12,16,17,18,19,27,28,29,30,31,32,33);");
            migrationBuilder.Sql("DELETE FROM [AssetClasses] WHERE [AssetClassId] IN (1,2,3,4,5,6);");
        }
    }
}
