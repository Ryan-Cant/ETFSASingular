CREATE TABLE [dbo].[Users] (
    [UserID]             INT             IDENTITY (1, 1) NOT NULL,
    [FirstName]          VARCHAR (50)    COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [LastName]           VARCHAR (50)    COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [UserName]           VARCHAR (50)    COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [Password]           VARBINARY (500) NOT NULL,
    [Salt]               BINARY (16)     NOT NULL,
    [PasswordChangeDate] DATETIME        NOT NULL,
    [CreatedDate]        DATETIME        NOT NULL,
    [CreatedBy]          INT             NULL,
    [FirstTimeLogin]     BIT             CONSTRAINT [DF_Users_FirstTimeLogin] DEFAULT ((1)) NOT NULL,
    [EmailAddress]       VARCHAR (100)   COLLATE SQL_Latin1_General_CP1_CI_AS CONSTRAINT [DF_Users_EmailAddress] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserID] ASC),
    CONSTRAINT [CK_Users_UserName_Required] CHECK (len([UserName])>(0)),
    CONSTRAINT [FK_Users_Users] FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users] ([UserID])
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_Unique_UserName]
    ON [dbo].[Users]([UserName] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'User name is required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Users', @level2type = N'CONSTRAINT', @level2name = N'CK_Users_UserName_Required';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'True when the user is created, set to false the first time they log in.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Users', @level2type = N'COLUMN', @level2name = N'FirstTimeLogin';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Who created the record.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Users', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and time the record was created.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Users', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Last time the password was changed / when the user was created.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Users', @level2type = N'COLUMN', @level2name = N'PasswordChangeDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Salt to be combined with plain text password. This is a guid that is changed whenever the user changes their password.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Users', @level2type = N'COLUMN', @level2name = N'Salt';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'SHA2_256 hashed password.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Users', @level2type = N'COLUMN', @level2name = N'Password';

