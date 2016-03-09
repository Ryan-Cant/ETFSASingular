CREATE TABLE [dbo].[Smses] (
    [SmsID]       INT           IDENTITY (1, 1) NOT NULL,
    [Message]     VARCHAR (459) NOT NULL,
    [CreatedDate] DATETIME      NOT NULL,
    [DateToSend]  DATETIME      NULL,
    [BulkInd]     BIT           NOT NULL,
    CONSTRAINT [PK_Smses] PRIMARY KEY CLUSTERED ([SmsID] ASC) WITH (FILLFACTOR = 80)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Bulk smses have a lower priority than normal smses. Normal smses will be sent first, even if they were created after bulk smses.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Smses', @level2type = N'COLUMN', @level2name = N'BulkInd';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date at which sms was created', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Smses', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Message text of sms', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Smses', @level2type = N'COLUMN', @level2name = N'Message';

