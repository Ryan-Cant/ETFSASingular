CREATE TABLE [dbo].[RecurringTradeRequestDetails] (
    [RecurringTradeRequestDetailID] INT   IDENTITY (1, 1) NOT NULL,
    [RecurringTradeRequestID]       INT   NOT NULL,
    [InstrumentID]                  INT   NOT NULL,
    [Amount]                        MONEY NOT NULL,
    CONSTRAINT [PK_RecurringTradeRequestDetails] PRIMARY KEY CLUSTERED ([RecurringTradeRequestDetailID] ASC),
    CONSTRAINT [CK_RecurringTradeRequestDetails] CHECK ([Amount]>(0)),
    CONSTRAINT [FK_RecurringTradeRequestDetails_Instruments] FOREIGN KEY ([InstrumentID]) REFERENCES [dbo].[Instruments] ([InstrumentID]),
    CONSTRAINT [FK_RecurringTradeRequestDetails_RecurringTradeRequests] FOREIGN KEY ([RecurringTradeRequestID]) REFERENCES [dbo].[RecurringTradeRequests] ([RecurringTradeRequestID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Amount to be invested in the instrument', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequestDetails', @level2type = N'COLUMN', @level2name = N'Amount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Instrument to be included for the debit order', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequestDetails', @level2type = N'COLUMN', @level2name = N'InstrumentID';

