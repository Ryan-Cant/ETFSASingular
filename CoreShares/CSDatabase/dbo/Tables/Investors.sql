CREATE TABLE [dbo].[Investors] (
    [InvestorID]        INT              IDENTITY (1, 1) NOT NULL,
    [RecordUID]         UNIQUEIDENTIFIER NOT NULL,
    [UserID]            INT              NOT NULL,
    [FirstName]         VARCHAR (200)    NOT NULL,
    [Surname]           VARCHAR (200)    NOT NULL,
    [EmailAddress]      VARCHAR (255)    NOT NULL,
    [OTPMethod]         INT              NULL,
    [CellNo]            VARCHAR (20)     CONSTRAINT [DF_Investors_CellNo] DEFAULT ('') NOT NULL,
    [IDNo]              VARCHAR (13)     CONSTRAINT [DF_Investors_IDNo] DEFAULT ('') NOT NULL,
    [BirthDate]         DATE             NULL,
    [InvestorTypeID]    INT              NULL,
    [TaxNumber]         VARCHAR (50)     CONSTRAINT [DF_Investors_TaxNumber] DEFAULT ('') NOT NULL,
    [CountryID]         INT              NULL,
    [ProvinceID]        INT              NULL,
    [AddressLine1]      VARCHAR (100)    CONSTRAINT [DF_Investors_AddressLine1] DEFAULT ('') NOT NULL,
    [AddressLine2]      VARCHAR (100)    CONSTRAINT [DF_Investors_AddressLine2] DEFAULT ('') NOT NULL,
    [City]              VARCHAR (100)    CONSTRAINT [DF_Investors_City] DEFAULT ('') NOT NULL,
    [Suburb]            VARCHAR (100)    CONSTRAINT [DF_Investors_Suburb] DEFAULT ('') NOT NULL,
    [PostalCode]        VARCHAR (10)     CONSTRAINT [DF_Investors_PostalCode] DEFAULT ('') NOT NULL,
    [FicaSubmittedDate] DATETIME         NULL,
    [FicaFailedReason]  VARCHAR (255)    CONSTRAINT [DF_Investors_FicaFailedReason] DEFAULT ('') NOT NULL,
    [FicaVerified]      BIT              NULL,
    [ReadyToInvest]     BIT              CONSTRAINT [DF_Investors_ReadyToInvest] DEFAULT ((0)) NOT NULL,
    [InvestorStatusID]  INT              CONSTRAINT [DF_Investors_InvestorStatusID] DEFAULT ((1)) NOT NULL,
    [tim_id]            VARCHAR (50)     CONSTRAINT [DF_Investors_TIMID] DEFAULT ('') NOT NULL,
    [OTP]               VARCHAR (10)     CONSTRAINT [DF_Investors_OneTimePin] DEFAULT ('') NOT NULL,
    [OTPExpiryDate]     DATETIME         NULL,
    CONSTRAINT [PK_Investors] PRIMARY KEY CLUSTERED ([InvestorID] ASC),
    CONSTRAINT [CK_Investors_Email_Required] CHECK (len([EmailAddress])>(0)),
    CONSTRAINT [CK_Investors_FirstName_Required] CHECK (len([FirstName])>(0)),
    CONSTRAINT [CK_Investors_Surname_Required] CHECK (len([Surname])>(0)),
    CONSTRAINT [FK_Investors_Countries] FOREIGN KEY ([CountryID]) REFERENCES [dbo].[Countries] ([CountryID]),
    CONSTRAINT [FK_Investors_InvestorStatus] FOREIGN KEY ([InvestorStatusID]) REFERENCES [dbo].[InvestorStatus] ([InvestorStatusID]),
    CONSTRAINT [FK_Investors_InvestorTypes] FOREIGN KEY ([InvestorTypeID]) REFERENCES [dbo].[InvestorTypes] ([InvestorTypeID]),
    CONSTRAINT [FK_Investors_Provinces] FOREIGN KEY ([ProvinceID]) REFERENCES [dbo].[Provinces] ([ProvinceID]),
    CONSTRAINT [FK_Investors_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID])
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IDNo_Unique]
    ON [dbo].[Investors]([IDNo] ASC) WHERE ([IDNo]<>'');


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_InvestorsRecordUID]
    ON [dbo].[Investors]([RecordUID] ASC) WITH (FILLFACTOR = 80);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Investors_Unique_UserID]
    ON [dbo].[Investors]([UserID] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Investors_Unique_Email]
    ON [dbo].[Investors]([EmailAddress] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'A user may not be linked to more than 1 Investor.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'INDEX', @level2name = N'IX_Investors_Unique_UserID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investor Email address must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'INDEX', @level2name = N'IX_Investors_Unique_Email';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Email address is required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'CONSTRAINT', @level2name = N'CK_Investors_Email_Required';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Country and Investor relationship', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'CONSTRAINT', @level2name = N'FK_Investors_Countries';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and time the generated one time pin expres on.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'OTPExpiryDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Random pin used to verify user (Valid until expiry date)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'OTP';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'ThisIsMe ID. Unique identifier for the ThisIsMe API', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'tim_id';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Current Status in the Investor sign on process.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'InvestorStatusID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Indicates that the Investor has completed the steps required to invest.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'ReadyToInvest';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Will be updated to true once Fica status has been validated.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'FicaVerified';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Reason for the FICA information being rejected by external party.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'FicaFailedReason';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Postal Code', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'PostalCode';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Physical Address line 2', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'AddressLine2';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Physical Address line 1', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'AddressLine1';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'South african Province from the Provinces table.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'ProvinceID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investor''s Income Tax Number.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'TaxNumber';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Individul or Organisation', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'InvestorTypeID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investor''s date of birth (Derived from the ID Number)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'BirthDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investors 13 digit South African ID number.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'IDNo';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investor''s Cellphone number', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'CellNo';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'One Time Pin Method (1 - Email ; 2 - SMS)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'OTPMethod';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The email address for this particular investor (The same address will be used as a user Login.)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'EmailAddress';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investor''s Surname', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'Surname';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investor''s First Name', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'FirstName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Linked user that the investor will log into the Website with.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'UserID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'GUID to unquely identify records with the font end application', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Investors', @level2type = N'COLUMN', @level2name = N'RecordUID';

