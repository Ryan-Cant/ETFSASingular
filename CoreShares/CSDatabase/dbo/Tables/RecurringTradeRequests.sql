CREATE TABLE [dbo].[RecurringTradeRequests] (
    [RecurringTradeRequestID] INT      IDENTITY (1, 1) NOT NULL,
    [PortfolioID]             INT      NOT NULL,
    [DebitOrderFrequencyID]   INT      NOT NULL,
    [EscalationPercentage]    MONEY    CONSTRAINT [DF_RecurringTradeRequests_EscalationPercentage] DEFAULT ((0)) NOT NULL,
    [DebitOrderDate]          DATE     NOT NULL,
    [StartDate]               DATE     NOT NULL,
    [EndDate]                 DATE     NULL,
    [SubmittedDateTime]       DATETIME NULL,
    [CreatedDateTime]         DATETIME CONSTRAINT [DF_RecurringTradeRequests_CreatedDateTime] DEFAULT (getdate()) NOT NULL,
    [ModifiedDateTime]        DATE     CONSTRAINT [DF_RecurringTradeRequests_ModifiedDateTime] DEFAULT (getdate()) NOT NULL,
    CONSTRAINT [PK_RecurringTradeRequests] PRIMARY KEY CLUSTERED ([RecurringTradeRequestID] ASC),
    CONSTRAINT [FK_RecurringTradeRequests_DebitOrderFrequencies] FOREIGN KEY ([DebitOrderFrequencyID]) REFERENCES [dbo].[DebitOrderFrequencies] ([DebitOrderFrequencyID]),
    CONSTRAINT [FK_RecurringTradeRequests_Portfolios] FOREIGN KEY ([PortfolioID]) REFERENCES [dbo].[Portfolios] ([PortfolioID])
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_PortfolioID_EndDate]
    ON [dbo].[RecurringTradeRequests]([PortfolioID] ASC, [EndDate] ASC) WHERE ([EndDate] IS NULL);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and time the investor modified the debit order.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'ModifiedDateTime';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and time the investor created the recurring debit order', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'CreatedDateTime';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and time the scheduler sent the recurring debit order instruction to Global', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'SubmittedDateTime';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date the recurring debit order was cancelled', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'EndDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date that the debit order is set to start', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'StartDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Day of the month that the debit order must go off the investors bank account', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'DebitOrderDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Annual percentage increase', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'EscalationPercentage';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Frequency of debit order (monthly)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'DebitOrderFrequencyID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Tax free or normal portfolio', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RecurringTradeRequests', @level2type = N'COLUMN', @level2name = N'PortfolioID';

