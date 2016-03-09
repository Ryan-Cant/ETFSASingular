CREATE TABLE [dbo].[InvestorEODBalances] (
    [InvestorBalanceID] INT              IDENTITY (1, 1) NOT NULL,
    [InvestorID]        INT              NOT NULL,
    [InstrumentID]      INT              NOT NULL,
    [BalanceDate]       INT              NOT NULL,
    [NoOfUnits]         DECIMAL (18, 10) NOT NULL,
    [Price]             DECIMAL (18, 10) NOT NULL,
    CONSTRAINT [PK_InvestorBalances] PRIMARY KEY CLUSTERED ([InvestorBalanceID] ASC),
    CONSTRAINT [FK_InvestorBalances_Instruments] FOREIGN KEY ([InstrumentID]) REFERENCES [dbo].[Instruments] ([InstrumentID]),
    CONSTRAINT [FK_InvestorBalances_Investors] FOREIGN KEY ([InvestorID]) REFERENCES [dbo].[Investors] ([InvestorID])
);

