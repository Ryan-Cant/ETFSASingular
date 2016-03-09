CREATE TABLE [dbo].[EmailAttachments] (
    [EmailAttachmentID]   INT           IDENTITY (1, 1) NOT NULL,
    [EmailID]             INT           NOT NULL,
    [AttachmentName]      VARCHAR (255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [AddressOfAttachment] VARCHAR (512) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [AttachmentData]      IMAGE         NULL,
    CONSTRAINT [PK_EmailAttachments] PRIMARY KEY CLUSTERED ([EmailAttachmentID] ASC),
    CONSTRAINT [CK_EmailAttachments] CHECK (len([AddressOfAttachment])>(0)),
    CONSTRAINT [FK_EmailAttachments_Emails] FOREIGN KEY ([EmailID]) REFERENCES [dbo].[Emails] ([EmailID]) ON DELETE CASCADE
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Data of Attachment', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailAttachments', @level2type = N'COLUMN', @level2name = N'AttachmentData';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Address of attachment', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailAttachments', @level2type = N'COLUMN', @level2name = N'AddressOfAttachment';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Name of the Attachment', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailAttachments', @level2type = N'COLUMN', @level2name = N'AttachmentName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Email to which this attachment belongs', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailAttachments', @level2type = N'COLUMN', @level2name = N'EmailID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EmailAttachments', @level2type = N'COLUMN', @level2name = N'EmailAttachmentID';

