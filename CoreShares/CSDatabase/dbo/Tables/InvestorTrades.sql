CREATE TABLE [dbo].[InvestorTrades] (
    [InvestorTradeID]   INT              IDENTITY (1, 1) NOT NULL,
    [PortfolioID]       INT              NOT NULL,
    [InvestorBalanceID] INT              NOT NULL,
    [InstrumentID]      INT              NOT NULL,
    [TradeDateTime]     INT              NOT NULL,
    [NoOfUnits]         DECIMAL (18, 10) NOT NULL,
    [Price]             DECIMAL (18, 10) NOT NULL,
    [ChangeDateTime]    DATETIME         NOT NULL,
    CONSTRAINT [PK_InvestorBalanceHistory] PRIMARY KEY CLUSTERED ([InvestorTradeID] ASC),
    CONSTRAINT [FK_InvestorBalanceHistory_Instruments] FOREIGN KEY ([InstrumentID]) REFERENCES [dbo].[Instruments] ([InstrumentID]),
    CONSTRAINT [FK_InvestorBalanceHistory_InvestorBalances] FOREIGN KEY ([InvestorBalanceID]) REFERENCES [dbo].[InvestorEODBalances] ([InvestorBalanceID]),
    CONSTRAINT [FK_InvestorTrades_Portfolios] FOREIGN KEY ([PortfolioID]) REFERENCES [dbo].[Portfolios] ([PortfolioID])
);

