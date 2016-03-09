CREATE TABLE [dbo].[SmsRecipients] (
    [SmsRecipientID] INT            IDENTITY (1, 1) NOT NULL,
    [SmsID]          INT            NOT NULL,
    [CellNo]         VARCHAR (15)   NOT NULL,
    [RecipientName]  VARCHAR (30)   NOT NULL,
    [SentDate]       DATETIME       NULL,
    [NotSentError]   VARCHAR (1024) NOT NULL,
    CONSTRAINT [PK_SmsRecipients] PRIMARY KEY CLUSTERED ([SmsRecipientID] ASC) WITH (FILLFACTOR = 80),
    CONSTRAINT [FK_SmsRecipients_Smses] FOREIGN KEY ([SmsID]) REFERENCES [dbo].[Smses] ([SmsID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date that sms was sent', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SmsRecipients', @level2type = N'COLUMN', @level2name = N'SentDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Name of recipient to recieve the message (not required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SmsRecipients', @level2type = N'COLUMN', @level2name = N'RecipientName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Cell No to be sent to', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SmsRecipients', @level2type = N'COLUMN', @level2name = N'CellNo';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Sms to be send', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SmsRecipients', @level2type = N'COLUMN', @level2name = N'SmsID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SmsRecipients', @level2type = N'COLUMN', @level2name = N'SmsRecipientID';

