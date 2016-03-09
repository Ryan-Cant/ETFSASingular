CREATE TABLE [dbo].[TradeRequests] (
    [TradeRequestID]    INT              IDENTITY (1, 1) NOT NULL,
    [RecordUID]         UNIQUEIDENTIFIER NOT NULL,
    [PortfolioID]       INT              NOT NULL,
    [InstrumentID]      INT              NOT NULL,
    [TradeTypeID]       INT              NOT NULL,
    [PaymentMethodID]   INT              NULL,
    [RequestDateTime]   DATETIME         NOT NULL,
    [NoOfUnits]         DECIMAL (18)     NULL,
    [Amount]            DECIMAL (18, 10) NULL,
    [Percentage]        MONEY            NULL,
    [SubmittedDateTime] DATETIME         NULL,
    [CancelledDateTime] DATETIME         NULL,
    [CancelledReason]   VARCHAR (200)    CONSTRAINT [DF_TradeRequests_CancelledReason] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_TradeRequests] PRIMARY KEY CLUSTERED ([TradeRequestID] ASC),
    CONSTRAINT [CK_TradeRequests_PaymentMethodID] CHECK (isnull([PaymentMethodID],(0))<>(3)),
    CONSTRAINT [FK_TradeRequests_Instruments] FOREIGN KEY ([InstrumentID]) REFERENCES [dbo].[Instruments] ([InstrumentID]),
    CONSTRAINT [FK_TradeRequests_PaymentMethods] FOREIGN KEY ([PaymentMethodID]) REFERENCES [dbo].[PaymentMethods] ([PaymentMethodID]),
    CONSTRAINT [FK_TradeRequests_Portfolios] FOREIGN KEY ([PortfolioID]) REFERENCES [dbo].[Portfolios] ([PortfolioID]),
    CONSTRAINT [FK_TradeRequests_TradeTypes] FOREIGN KEY ([TradeTypeID]) REFERENCES [dbo].[TradeTypes] ([TradeTypeID])
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_TradeRequests_RecordUID]
    ON [dbo].[TradeRequests]([RecordUID] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Recurring debit orders are not allowed', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'CONSTRAINT', @level2name = N'CK_TradeRequests_PaymentMethodID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'reason/error for failed submission of trade request', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'COLUMN', @level2name = N'CancelledReason';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and time the request failed to submit', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'COLUMN', @level2name = N'CancelledDateTime';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date the Trade request was successfully submitted to Global.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'COLUMN', @level2name = N'SubmittedDateTime';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Maximum amount in Percentage', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'COLUMN', @level2name = N'Percentage';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Payment method that will be used to action the trade.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'COLUMN', @level2name = N'PaymentMethodID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'COLUMN', @level2name = N'PortfolioID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'GUID to unquely identify records with the font end application', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeRequests', @level2type = N'COLUMN', @level2name = N'RecordUID';

