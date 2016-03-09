CREATE TABLE [dbo].[EmailVerificationTypes] (
    [EmailVerificationTypeID] INT          IDENTITY (1, 1) NOT NULL,
    [EmailVerificationType]   VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_EmailVerificationTypes] PRIMARY KEY CLUSTERED ([EmailVerificationTypeID] ASC),
    CONSTRAINT [CK_EmailVerificationTypes_EmailVerificationType] CHECK (len([EmailVerificationType])>(0)),
    CONSTRAINT [FK_EmailVerificationTypes_EmailVerificationTypes] FOREIGN KEY ([EmailVerificationTypeID]) REFERENCES [dbo].[EmailVerificationTypes] ([EmailVerificationTypeID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Email Verification Type is required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerificationTypes', @level2type = N'CONSTRAINT', @level2name = N'CK_EmailVerificationTypes_EmailVerificationType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'This type will define which functionality should be actioned for an Email Verification.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailVerificationTypes', @level2type = N'COLUMN', @level2name = N'EmailVerificationType';

