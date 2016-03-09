CREATE TABLE [dbo].[Emails] (
    [EmailID]          INT            IDENTITY (1, 1) NOT NULL,
    [ToEmailAddress]   VARCHAR (1000) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [FromEmailAddress] VARCHAR (100)  COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [FriendlyFrom]     VARCHAR (50)   COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [Subject]          VARCHAR (255)  COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [Body]             TEXT           COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [CCEmailAddresses] VARCHAR (1000) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [CreatedBy]        VARCHAR (255)  COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [CreatedDate]      DATETIME       CONSTRAINT [DF_Emails_CreatedDate] DEFAULT (getdate()) NOT NULL,
    [DateToSend]       DATETIME       NULL,
    [SentDate]         DATETIME       NULL,
    [NotSentError]     VARCHAR (1024) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [Ignore]           BIT            CONSTRAINT [DF_Emails_Ignore] DEFAULT ((0)) NOT NULL,
    [BulkInd]          BIT            CONSTRAINT [DF_Emails_BulkInd] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Emails] PRIMARY KEY CLUSTERED ([EmailID] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Normal (BulkInd = false) emails will always be sent before bulk emails. Set to true if sending out a large batch of emails.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'BulkInd';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Tick indicates that this email will be ignored', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'Ignore';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Any errors encountered during sending', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'NotSentError';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date on which email was sent', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'SentDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date to send the email (will be 5 minutes after this date)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'DateToSend';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date on which email was created', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Person who initiated creation of this email', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Any other employees that email should be sent to', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'CCEmailAddresses';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Body of email', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'Body';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Subject of Email', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'Subject';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Friendly name of sender', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'FriendlyFrom';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Email address of the sender', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'FromEmailAddress';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Email Address to which email should be sent', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'ToEmailAddress';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Emails', @level2type = N'COLUMN', @level2name = N'EmailID';

