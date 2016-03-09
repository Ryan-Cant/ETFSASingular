CREATE TABLE [dbo].[Registrations] (
    [RegistrationID] INT              IDENTITY (1, 1) NOT NULL,
    [RecordUID]      UNIQUEIDENTIFIER NOT NULL,
    [FirstName]      VARCHAR (200)    NOT NULL,
    [Surname]        VARCHAR (200)    NOT NULL,
    [EmailAddress]   VARCHAR (255)    NOT NULL,
    [Password]       VARBINARY (500)  NOT NULL,
    [Salt]           BINARY (16)      NOT NULL,
    [CreatedDate]    DATETIME         NOT NULL,
    [Activated]      BIT              CONSTRAINT [DF_Registrations_Registered] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Registrations] PRIMARY KEY CLUSTERED ([RegistrationID] ASC),
    CONSTRAINT [CK_Registrations_EmailAddress_Required] CHECK (len([EmailAddress])>(0)),
    CONSTRAINT [CK_Registrations_FirstName_Required] CHECK (len([FirstName])>(0)),
    CONSTRAINT [CK_Registrations_Surname_Required] CHECK (len([Surname])>(0))
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Registrations_Unique_EmailAddress]
    ON [dbo].[Registrations]([EmailAddress] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_RegistrationsRecordUID]
    ON [dbo].[Registrations]([RecordUID] ASC) WITH (FILLFACTOR = 80);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Registration Email address must be unique ', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Registrations', @level2type = N'INDEX', @level2name = N'IX_Registrations_Unique_EmailAddress';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Once the user has confirmed their email address, Activated will be updated to true and an Investor and User will be created.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Registrations', @level2type = N'COLUMN', @level2name = N'Activated';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Salt to be combined with plain text password. This is a guid that is changed whenever the user changes their password.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Registrations', @level2type = N'COLUMN', @level2name = N'Salt';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'SHA2_256 hashed password.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Registrations', @level2type = N'COLUMN', @level2name = N'Password';

