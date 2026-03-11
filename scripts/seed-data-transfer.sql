-- ============================================================================
-- Seed Data Transfer: etfsa_neo_dev -> etfsa-piped
-- Transfers: Lookup data, User 1 (admin), Investors 4,7,9,10 + all related
-- ============================================================================

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;

BEGIN TRANSACTION;

BEGIN TRY

    PRINT '=== Phase 1: Lookup / Maintenance Tables ===';

    -- ---- Countries ----
    PRINT 'Transferring Countries...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.Countries ON;
    INSERT INTO [etfsa-piped].dbo.Countries (CountryId, CountryName, CountryCode, ModifiedBy, ModifiedOn)
    SELECT CountryID, CountryName, ISNULL(ISOCode, 'UNK'), 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.Countries;
    SET IDENTITY_INSERT [etfsa-piped].dbo.Countries OFF;
    PRINT '  -> Countries done.';

    -- ---- Provinces ----
    PRINT 'Transferring Provinces...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.Provinces ON;
    INSERT INTO [etfsa-piped].dbo.Provinces (ProvinceId, ProvinceName, CountryId, ModifiedBy, ModifiedOn)
    SELECT ProvinceID, Province, 1, 1, GETDATE()  -- Default CountryId=1 (South Africa)
    FROM [etfsa_neo_dev].dbo.Provinces;
    SET IDENTITY_INSERT [etfsa-piped].dbo.Provinces OFF;
    PRINT '  -> Provinces done.';

    -- ---- InvestorTypes ----
    PRINT 'Transferring InvestorTypes...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorTypes ON;
    INSERT INTO [etfsa-piped].dbo.InvestorTypes (InvestorTypeId, InvestorTypeName, WorkflowId, ModifiedBy, ModifiedOn)
    SELECT InvestorTypeID, InvestorType, NULL, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorTypes;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorTypes OFF;
    PRINT '  -> InvestorTypes done.';

    -- ---- InvestorStatuses ----
    PRINT 'Transferring InvestorStatuses...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorStatuses ON;
    INSERT INTO [etfsa-piped].dbo.InvestorStatuses (InvestorStatusId, InvestorStatusName, ModifiedBy, ModifiedOn)
    SELECT InvestorStatusID, InvestorStatus, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorStatus;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorStatuses OFF;
    PRINT '  -> InvestorStatuses done.';

    -- ---- InvestorFicaStatuses ----
    PRINT 'Transferring InvestorFicaStatuses...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorFicaStatuses ON;
    INSERT INTO [etfsa-piped].dbo.InvestorFicaStatuses (InvestorFicaStatusId, InvestorFicaStatusName, ModifiedBy, ModifiedOn)
    SELECT InvestorFICAStatusID, InvestorFICAStatus, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorFICAStatuses;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorFicaStatuses OFF;
    PRINT '  -> InvestorFicaStatuses done.';

    -- ---- Banks ----
    PRINT 'Transferring Banks...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.Banks ON;
    INSERT INTO [etfsa-piped].dbo.Banks (BankId, BankName, DefaultBranchCode, ImportDate, ModifiedBy, ModifiedOn)
    SELECT BankID, BankName, DefaultBranchCode, ImportDate, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.Banks;
    SET IDENTITY_INSERT [etfsa-piped].dbo.Banks OFF;
    PRINT '  -> Banks done.';

    -- ---- BankAccountTypes ----
    PRINT 'Transferring BankAccountTypes...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.BankAccountTypes ON;
    INSERT INTO [etfsa-piped].dbo.BankAccountTypes (BankAccountTypeId, BankAccountTypeName, GlobalBankAccountType, ModifiedBy, ModifiedOn)
    SELECT BankAccountTypeID, BankAccountType, GlobalBankAccountType, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.BankAccountTypes;
    SET IDENTITY_INSERT [etfsa-piped].dbo.BankAccountTypes OFF;
    PRINT '  -> BankAccountTypes done.';

    -- ---- DocumentTypes ----
    PRINT 'Transferring DocumentTypes...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.DocumentTypes ON;
    INSERT INTO [etfsa-piped].dbo.DocumentTypes (DocumentTypeId, DocumentTypeName, BankingDocumentInd, ModifiedBy, ModifiedOn)
    SELECT DocumentTypeID, DocumentType, BankingDocumentInd, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.DocumentTypes;
    SET IDENTITY_INSERT [etfsa-piped].dbo.DocumentTypes OFF;
    PRINT '  -> DocumentTypes done.';

    -- ---- PortfolioTypes ----
    PRINT 'Transferring PortfolioTypes...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.PortfolioTypes ON;
    INSERT INTO [etfsa-piped].dbo.PortfolioTypes (PortfolioTypeId, PortfolioTypeName, TaxFree, ModifiedBy, ModifiedOn)
    SELECT PortfolioTypeID, PortfolioType, TaxFree, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.PortfolioTypes;
    SET IDENTITY_INSERT [etfsa-piped].dbo.PortfolioTypes OFF;
    PRINT '  -> PortfolioTypes done.';

    -- ---- CallType (singular - referenced by UserComments FK) ----
    PRINT 'Transferring CallType...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.CallType ON;
    INSERT INTO [etfsa-piped].dbo.CallType (CallTypeId, CallTypeName, ModifiedBy, ModifiedOn)
    SELECT CallTypeID, CallType, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.CallTypes;
    SET IDENTITY_INSERT [etfsa-piped].dbo.CallType OFF;
    PRINT '  -> CallType done.';

    -- ---- CallTypes (plural - separate table) ----
    PRINT 'Transferring CallTypes...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.CallTypes ON;
    INSERT INTO [etfsa-piped].dbo.CallTypes (CallTypeId, CallTypeName, ModifiedBy, ModifiedOn)
    SELECT CallTypeID, CallType, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.CallTypes;
    SET IDENTITY_INSERT [etfsa-piped].dbo.CallTypes OFF;
    PRINT '  -> CallTypes done.';

    -- ---- CommunicationPreferenceTypes ----
    PRINT 'Transferring CommunicationPreferenceTypes...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.CommunicationPreferenceTypes ON;
    INSERT INTO [etfsa-piped].dbo.CommunicationPreferenceTypes (CommunicationPreferenceTypeId, CommunicationPreferenceTypeName, ModifiedBy, ModifiedOn)
    SELECT CommunicationPreferenceTypeID, CommunicationPreferenceType, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.CommunicationPreferenceTypes;
    SET IDENTITY_INSERT [etfsa-piped].dbo.CommunicationPreferenceTypes OFF;
    PRINT '  -> CommunicationPreferenceTypes done.';

    -- ============================================================================
    PRINT '';
    PRINT '=== Phase 2: Security / User Tables ===';

    -- ---- SecurityRoles ----
    PRINT 'Transferring SecurityRoles...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityRoles ON;
    INSERT INTO [etfsa-piped].dbo.SecurityRoles (SecurityRoleId, SecurityRoleName)
    SELECT SecurityRoleID, SecurityRole
    FROM [etfsa_neo_dev].dbo.SecurityRoles;
    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityRoles OFF;
    PRINT '  -> SecurityRoles done.';

    -- ---- SecurityGroups ----
    PRINT 'Transferring SecurityGroups...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityGroups ON;
    INSERT INTO [etfsa-piped].dbo.SecurityGroups (SecurityGroupId, SecurityGroupName)
    SELECT SecurityGroupID, SecurityGroup
    FROM [etfsa_neo_dev].dbo.SecurityGroups;
    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityGroups OFF;
    PRINT '  -> SecurityGroups done.';

    -- ---- SecurityGroupRoles ----
    PRINT 'Transferring SecurityGroupRoles...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityGroupRoles ON;
    INSERT INTO [etfsa-piped].dbo.SecurityGroupRoles (SecurityGroupRoleId, SecurityGroupId, SecurityRoleId)
    SELECT SecurityGroupRoleID, SecurityGroupID, SecurityRoleID
    FROM [etfsa_neo_dev].dbo.SecurityGroupRoles;
    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityGroupRoles OFF;
    PRINT '  -> SecurityGroupRoles done.';

    -- ---- Users (UserID = 1) ----
    PRINT 'Transferring User 1...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.Users ON;
    INSERT INTO [etfsa-piped].dbo.Users (
        UserId, [Guid], UserName, EmailAddress, [Password], Salt,
        FirstName, LastName, PasswordChangeDate, ResetState,
        FirstTimeLogin, Inactive, IsActive, LastLoginDate,
        ModifiedBy, ModifiedOn
    )
    SELECT
        UserID,
        NEWID(),                          -- Generate Guid
        UserName,
        CASE WHEN EmailAddress = '' THEN 'admin@etfsa.co.za' ELSE EmailAddress END,
        [Password],
        CAST(Salt AS varbinary(max)),     -- binary(16) -> varbinary(max)
        FirstName,
        LastName,
        PasswordChangeDate,
        CAST(CASE WHEN ResetState = 0 THEN 0 ELSE 1 END AS bit),  -- int -> bit
        FirstTimeLogin,
        Inactive,
        CAST(1 AS bit),                   -- IsActive = true
        NULL,                             -- LastLoginDate
        1,                                -- ModifiedBy (self)
        GETDATE()                         -- ModifiedOn
    FROM [etfsa_neo_dev].dbo.Users
    WHERE UserID = 1;
    SET IDENTITY_INSERT [etfsa-piped].dbo.Users OFF;
    PRINT '  -> User 1 done.';

    -- ---- SecurityGroupUsers (User 1 -> Administrator group + existing memberships) ----
    PRINT 'Transferring SecurityGroupUsers for User 1...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityGroupUsers ON;

    -- Transfer existing group memberships
    INSERT INTO [etfsa-piped].dbo.SecurityGroupUsers (SecurityGroupUserId, SecurityGroupId, UserId)
    SELECT SecurityGroupUserID, SecurityGroupID, UserID
    FROM [etfsa_neo_dev].dbo.SecurityGroupUsers
    WHERE UserID = 1;

    -- Also add User 1 to Administrator group (SecurityGroupId=2) if not already there
    IF NOT EXISTS (
        SELECT 1 FROM [etfsa-piped].dbo.SecurityGroupUsers
        WHERE SecurityGroupId = 2 AND UserId = 1
    )
    BEGIN
        DECLARE @maxSGUId int;
        SELECT @maxSGUId = ISNULL(MAX(SecurityGroupUserId), 0) FROM [etfsa-piped].dbo.SecurityGroupUsers;
        INSERT INTO [etfsa-piped].dbo.SecurityGroupUsers (SecurityGroupUserId, SecurityGroupId, UserId)
        VALUES (@maxSGUId + 1, 2, 1);
        PRINT '  -> Added User 1 to Administrator group.';
    END

    SET IDENTITY_INSERT [etfsa-piped].dbo.SecurityGroupUsers OFF;
    PRINT '  -> SecurityGroupUsers done.';

    -- ============================================================================
    PRINT '';
    PRINT '=== Phase 3: Investor Data ===';

    -- ---- Investors (IDs 4,7,9,10) ----
    PRINT 'Transferring Investors...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.Investors ON;
    INSERT INTO [etfsa-piped].dbo.Investors (
        InvestorId, InvestorTypeId, InvestorStatusId,
        FirstNames, Surname, DateOfBirth, Gender, IDNumber,
        PassportNo, ForeignTaxNo, TelephoneNo, CellphoneNo, FaxNo,
        EmailAddress, AddressLine1, AddressLine2, City, PostalCode,
        ProvinceId, CountryId, InvestorSourceId, RiaInvestor,
        SourceOfFunds, SourceOfWealth,
        OTP, OTPExpiryDate, OTPCommunicationPreferenceTypeID,
        OTPLockoutTime, FailedCount,
        FicaVerified, FicaStatusIdIdentity, FicaStatusIdAddress, FicaStatusIdTaxNumber,
        ReadyToInvest, UserID, Inactive, ExternalRegistrationId,
        ModifiedBy, ModifiedOn, CreatedBy, CreatedOn
    )
    SELECT
        InvestorID,
        ISNULL(InvestorTypeID, 1),
        InvestorStatusID,
        FirstName,                                        -- FirstName -> FirstNames
        Surname,
        BirthDate,                                        -- BirthDate -> DateOfBirth
        LEFT(Gender, 1),                                  -- varchar(20) -> nvarchar(1)
        IDNo,                                             -- IDNo -> IDNumber
        NULL,                                             -- PassportNo (not in source)
        NULL,                                             -- ForeignTaxNo (not in source)
        NULL,                                             -- TelephoneNo (not in source)
        CellNo,                                           -- CellNo -> CellphoneNo
        NULL,                                             -- FaxNo (not in source)
        EmailAddress,
        NULLIF(AddressLine1, ''),
        NULLIF(AddressLine2, ''),
        NULLIF(City, ''),
        NULLIF(PostalCode, ''),
        NULLIF(ProvinceID, 0),
        NULLIF(CountryID, 0),
        NULL,                                             -- InvestorSourceId (not in source)
        CAST(0 AS bit),                                   -- RiaInvestor default
        NULL,                                             -- SourceOfFunds
        NULL,                                             -- SourceOfWealth
        NULLIF(OTP, ''),
        OTPExpiryDate,
        OTPCommunicationPreferenceTypeID,
        OTPLockoutTime,
        FailedCount,
        ISNULL(FicaVerified, CAST(0 AS bit)),
        NULLIF(InvestorFICAStatusIDIdentity, 0),          -- Map 0 -> NULL for nullable FK
        NULLIF(InvestorFICAStatusIDAddress, 0),
        NULLIF(InvestorFICAStatusIDTaxNumber, 0),
        ReadyToInvest,
        UserID,
        CAST(0 AS bit),                                   -- Inactive default false
        NULL,                                             -- ExternalRegistrationId
        1,                                                -- ModifiedBy
        GETDATE(),                                        -- ModifiedOn
        1,                                                -- CreatedBy
        GETDATE()                                         -- CreatedOn
    FROM [etfsa_neo_dev].dbo.Investors
    WHERE InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.Investors OFF;
    PRINT '  -> Investors done.';

    -- ---- Portfolios ----
    PRINT 'Transferring Portfolios...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.Portfolios ON;
    INSERT INTO [etfsa-piped].dbo.Portfolios (
        PortfolioId, InvestorId, PortfolioTypeId, PrimaryInd,
        TermsAcceptedDate, ClosedDate, ReinvestDividends,
        ContractCreatedDate, ContractNumber, TauContractOid,
        ModifiedBy, ModifiedOn
    )
    SELECT
        PortfolioID, InvestorID, PortfolioTypeID, PrimaryInd,
        TermsAcceptedDate, ClosedDate, ReinvestDividends,
        ContractCreatedDate, NULL, NULL,
        1, GETDATE()
    FROM [etfsa_neo_dev].dbo.Portfolios
    WHERE InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.Portfolios OFF;
    PRINT '  -> Portfolios done.';

    -- ---- InvestorBankDetails ----
    PRINT 'Transferring InvestorBankDetails...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorBankDetails ON;
    INSERT INTO [etfsa-piped].dbo.InvestorBankDetails (
        InvestorBankDetailId, InvestorId, BankId, AccountNo, BankAccountTypeId,
        BranchCode, AccountName, FirstName, Surname,
        BankDetailAuthorisedDate, OldInd, FailedMessage,
        TauBankOid, ThirdPartyIDNo, ModifiedBy, ModifiedOn
    )
    SELECT
        InvestorBankDetailID, InvestorID, BankID, AccountNo, BankAccountTypeID,
        BranchCode, AccountName, NULL, NULL,
        BankDetailAuthorisedDate, OldInd, NULLIF(FailedMessage, ''),
        NULL, NULLIF(ThirdPartyIDNo, ''),
        1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorBankDetails
    WHERE InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorBankDetails OFF;
    PRINT '  -> InvestorBankDetails done.';

    -- ---- InvestorBankDetailDocuments ----
    PRINT 'Transferring InvestorBankDetailDocuments...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorBankDetailDocuments ON;
    INSERT INTO [etfsa-piped].dbo.InvestorBankDetailDocuments (
        InvestorBankDetailDocumentId, InvestorBankDetailId,
        DocumentId, DocumentTypeId, DocumentName,
        ModifiedBy, ModifiedOn
    )
    SELECT
        ibd.InvestorBankDetailDocumentID,
        ibd.InvestorBankDetailID,
        ibd.DocumentID,
        ibd.DocumentTypeID,
        NULL,                              -- DocumentName not in source
        1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorBankDetailDocuments ibd
    INNER JOIN [etfsa_neo_dev].dbo.InvestorBankDetails bd
        ON ibd.InvestorBankDetailID = bd.InvestorBankDetailID
    WHERE bd.InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorBankDetailDocuments OFF;
    PRINT '  -> InvestorBankDetailDocuments done.';

    -- ---- InvestorDocuments ----
    PRINT 'Transferring InvestorDocuments...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorDocuments ON;
    INSERT INTO [etfsa-piped].dbo.InvestorDocuments (
        InvestorDocumentId, InvestorId, DocumentId, DocumentTypeId,
        DocumentName, PortfolioTypeId, ModifiedBy, ModifiedOn
    )
    SELECT
        InvestorDocumentID, InvestorID, DocumentID, DocumentTypeID,
        NULL,                              -- DocumentName not in source
        PortfolioTypeID,
        1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorDocuments
    WHERE InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorDocuments OFF;
    PRINT '  -> InvestorDocuments done.';

    -- ---- InvestorForeignTaxes ----
    PRINT 'Transferring InvestorForeignTaxes...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorForeignTaxes ON;
    INSERT INTO [etfsa-piped].dbo.InvestorForeignTaxes (
        InvestorForeignTaxId, InvestorId, TaxNumber, CountryId,
        ModifiedBy, ModifiedOn
    )
    SELECT
        InvestorForeignTaxID, InvestorID, TaxNumber, CountryID,
        1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorForeignTaxes
    WHERE InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorForeignTaxes OFF;
    PRINT '  -> InvestorForeignTaxes done.';

    -- ---- InvestorHistories ----
    PRINT 'Transferring InvestorHistories...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorHistories ON;
    INSERT INTO [etfsa-piped].dbo.InvestorHistories (
        InvestorHistoryId, InvestorId,
        FirstName, Surname, IDNo, Title, IDTypeId, UserName,
        TaxNumber, AddressLine1, AddressLine2, AddressLine3,
        City, Suburb, PostalCode, ProvinceId, CountryId, Country,
        EmailAddress, CellNo, RequiresInvestmentAdvice,
        PassportCountryOfIssueId, CountryOfIssue,
        UserIDChanged, UserIDAuthorised,
        CreateDateTime, AuthDateTime, ChangeStatus
    )
    SELECT
        h.InvestorHistoryID,
        h.InvestorID,
        h.FirstName, h.Surname, h.IDNo, h.Title,
        NULLIF(h.IDTypeID, 0),
        h.UserName,
        h.TaxNumber,
        h.AddressLine1, h.AddressLine2, h.AddressLine3,
        h.City, h.Suburb, h.PostalCode,
        NULLIF(h.ProvinceID, 0),
        NULLIF(h.CountryID, 0),
        c.CountryName,                     -- Populate Country name from join
        h.EmailAddress, h.CellNo,
        h.RequiresInvestmentAdvice,
        h.PassportCountryOfIssueID,
        pc.CountryName,                    -- Populate CountryOfIssue from join
        h.UserIDChanged, h.UserIDAuthorised,
        h.CreateDateTime, h.AuthDateTime, h.ChangeStatus
    FROM [etfsa_neo_dev].dbo.InvestorHistory h
    LEFT JOIN [etfsa_neo_dev].dbo.Countries c ON h.CountryID = c.CountryID
    LEFT JOIN [etfsa_neo_dev].dbo.Countries pc ON h.PassportCountryOfIssueID = pc.CountryID
    WHERE h.InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorHistories OFF;
    PRINT '  -> InvestorHistories done.';

    -- ---- InvestorStatusHistories ----
    PRINT 'Transferring InvestorStatusHistories...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorStatusHistories ON;
    INSERT INTO [etfsa-piped].dbo.InvestorStatusHistories (
        InvestorStatusHistoryId, InvestorId, InvestorStatusId, CreatedDate
    )
    SELECT
        InvestorStatusHistoryID, InvestorID, InvestorStatusID, CreatedDate
    FROM [etfsa_neo_dev].dbo.InvestorStatusHistory
    WHERE InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorStatusHistories OFF;
    PRINT '  -> InvestorStatusHistories done.';

    -- ---- InvestorLinks (only where both investors are in range 4-10) ----
    PRINT 'Transferring InvestorLinks...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorLinks ON;
    INSERT INTO [etfsa-piped].dbo.InvestorLinks (
        InvestorLinkId, InvestorId, LinkedInvestorId, DocumentId,
        Capacity, CreatedDate, InactiveDate,
        IsAuthorisedPerson, IsMember, IsControllingMember,
        OwnershipPercentage, ModifiedBy, ModifiedOn
    )
    SELECT
        InvestorLinkID, InvestorID, LinkedInvestorID, DocumentID,
        Capacity, CreatedDate, InactiveDate,
        IsAuthorisedPerson, IsMember, IsControllingMember,
        OwnershipPercentage, 1, GETDATE()
    FROM [etfsa_neo_dev].dbo.InvestorLinks
    WHERE InvestorID BETWEEN 4 AND 10
      AND LinkedInvestorID BETWEEN 4 AND 10;  -- Only links where both investors exist
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorLinks OFF;
    PRINT '  -> InvestorLinks done (skipped links to investors outside range 4-10).';

    -- ---- InvestorCommunicationPreferences ----
    PRINT 'Transferring InvestorCommunicationPreferences...';
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorCommunicationPreferences ON;
    INSERT INTO [etfsa-piped].dbo.InvestorCommunicationPreferences (
        InvestorCommunicationPreferenceId, InvestorId, CommunicationPreferenceTypeId
    )
    SELECT
        InvestorCommunicationPreferenceID, InvestorID, CommunicationPreferenceTypeID
    FROM [etfsa_neo_dev].dbo.InvestorCommunicationPreferences
    WHERE InvestorID BETWEEN 4 AND 10;
    SET IDENTITY_INSERT [etfsa-piped].dbo.InvestorCommunicationPreferences OFF;
    PRINT '  -> InvestorCommunicationPreferences done.';

    -- ---- NOTE: Skipped tables ----
    -- InvestorChangeLogs: 0 records for investors 4-10
    -- InvestorOriginalLogs: 0 records for investors 4-10
    -- PoliticalSensitivities: 0 records for investors 4-10
    -- UserComments: Source table lacks InvestorID column (schema mismatch, cannot transfer)

    -- ============================================================================
    PRINT '';
    PRINT '=== Phase 4: Reseed Identity Columns ===';

    -- Reseed identity values to prevent conflicts with future inserts
    DECLARE @maxId int;

    SELECT @maxId = MAX(CountryId) FROM [etfsa-piped].dbo.Countries;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.Countries', RESEED, @maxId);

    SELECT @maxId = MAX(ProvinceId) FROM [etfsa-piped].dbo.Provinces;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.Provinces', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorTypeId) FROM [etfsa-piped].dbo.InvestorTypes;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorTypes', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorStatusId) FROM [etfsa-piped].dbo.InvestorStatuses;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorStatuses', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorFicaStatusId) FROM [etfsa-piped].dbo.InvestorFicaStatuses;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorFicaStatuses', RESEED, @maxId);

    SELECT @maxId = MAX(BankId) FROM [etfsa-piped].dbo.Banks;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.Banks', RESEED, @maxId);

    SELECT @maxId = MAX(BankAccountTypeId) FROM [etfsa-piped].dbo.BankAccountTypes;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.BankAccountTypes', RESEED, @maxId);

    SELECT @maxId = MAX(DocumentTypeId) FROM [etfsa-piped].dbo.DocumentTypes;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.DocumentTypes', RESEED, @maxId);

    SELECT @maxId = MAX(PortfolioTypeId) FROM [etfsa-piped].dbo.PortfolioTypes;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.PortfolioTypes', RESEED, @maxId);

    SELECT @maxId = MAX(CallTypeId) FROM [etfsa-piped].dbo.CallType;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.CallType', RESEED, @maxId);

    SELECT @maxId = MAX(CallTypeId) FROM [etfsa-piped].dbo.CallTypes;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.CallTypes', RESEED, @maxId);

    SELECT @maxId = MAX(CommunicationPreferenceTypeId) FROM [etfsa-piped].dbo.CommunicationPreferenceTypes;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.CommunicationPreferenceTypes', RESEED, @maxId);

    SELECT @maxId = MAX(SecurityRoleId) FROM [etfsa-piped].dbo.SecurityRoles;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.SecurityRoles', RESEED, @maxId);

    SELECT @maxId = MAX(SecurityGroupId) FROM [etfsa-piped].dbo.SecurityGroups;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.SecurityGroups', RESEED, @maxId);

    SELECT @maxId = MAX(SecurityGroupRoleId) FROM [etfsa-piped].dbo.SecurityGroupRoles;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.SecurityGroupRoles', RESEED, @maxId);

    SELECT @maxId = MAX(SecurityGroupUserId) FROM [etfsa-piped].dbo.SecurityGroupUsers;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.SecurityGroupUsers', RESEED, @maxId);

    SELECT @maxId = MAX(UserId) FROM [etfsa-piped].dbo.Users;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.Users', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorId) FROM [etfsa-piped].dbo.Investors;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.Investors', RESEED, @maxId);

    SELECT @maxId = MAX(PortfolioId) FROM [etfsa-piped].dbo.Portfolios;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.Portfolios', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorBankDetailId) FROM [etfsa-piped].dbo.InvestorBankDetails;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorBankDetails', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorBankDetailDocumentId) FROM [etfsa-piped].dbo.InvestorBankDetailDocuments;
    IF @maxId IS NOT NULL
        DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorBankDetailDocuments', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorDocumentId) FROM [etfsa-piped].dbo.InvestorDocuments;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorDocuments', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorForeignTaxId) FROM [etfsa-piped].dbo.InvestorForeignTaxes;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorForeignTaxes', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorHistoryId) FROM [etfsa-piped].dbo.InvestorHistories;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorHistories', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorStatusHistoryId) FROM [etfsa-piped].dbo.InvestorStatusHistories;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorStatusHistories', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorLinkId) FROM [etfsa-piped].dbo.InvestorLinks;
    IF @maxId IS NOT NULL
        DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorLinks', RESEED, @maxId);

    SELECT @maxId = MAX(InvestorCommunicationPreferenceId) FROM [etfsa-piped].dbo.InvestorCommunicationPreferences;
    DBCC CHECKIDENT ('[etfsa-piped].dbo.InvestorCommunicationPreferences', RESEED, @maxId);

    PRINT '  -> Identity columns reseeded.';

    -- ============================================================================
    PRINT '';
    PRINT '=== Transfer Complete ===';
    PRINT '';

    COMMIT TRANSACTION;
    PRINT 'Transaction committed successfully.';

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'ERROR: Transaction rolled back!';
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS varchar(20));
    PRINT 'Error Message: ' + ERROR_MESSAGE();
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS varchar(20));
END CATCH
