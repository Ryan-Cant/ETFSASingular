CREATE TABLE [dbo].[EmailVerifications] (
    [EmailVerificationID]     INT           IDENTITY (1, 1) NOT NULL,
    [EmailAddress]            VARCHAR (255) CONSTRAINT [DF_EmailVerifications_EmailAddress] DEFAULT ('') NOT NULL,
    [EmailVerificationTypeID] INT           NULL,
    [PrimaryKeyID]            INT           NULL,
    [Salt]                    VARCHAR (255) NOT NULL,
    [ValidUntilDate]          DATETIME      NULL,
    [VerifiedDate]            DATETIME      NULL,
    CONSTRAINT [PK_EmailVerifications] PRIMARY KEY CLUSTERED ([EmailVerificationID] ASC),
    CONSTRAINT [FK_EmailVerifications_EmailVerificationTypes] FOREIGN KEY ([EmailVerificationTypeID]) REFERENCES [dbo].[EmailVerificationTypes] ([EmailVerificationTypeID])
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_EmailVerifications_Salt_Unique]
    ON [dbo].[EmailVerifications]([Salt] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Salt must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerifications', @level2type = N'INDEX', @level2name = N'IX_EmailVerifications_Salt_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date the email verification was actioned. (Cannot be used after again)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerifications', @level2type = N'COLUMN', @level2name = N'VerifiedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date the verification expires.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerifications', @level2type = N'COLUMN', @level2name = N'ValidUntilDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'This is the random identifier used when sending an email verification message.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerifications', @level2type = N'COLUMN', @level2name = N'Salt';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Primary key of the linked table for this email verification.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerifications', @level2type = N'COLUMN', @level2name = N'PrimaryKeyID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'This type will define which functionality the verification relates to.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerifications', @level2type = N'COLUMN', @level2name = N'EmailVerificationTypeID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Email address the email was sent to.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerifications', @level2type = N'COLUMN', @level2name = N'EmailAddress';

