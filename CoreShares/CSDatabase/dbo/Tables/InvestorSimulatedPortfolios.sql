CREATE TABLE [dbo].[InvestorSimulatedPortfolios] (
    [InvestorSimulatedPortfolioID] INT              NOT NULL,
    [InvestorID]                   INT              NOT NULL,
    [InstrumentID]                 INT              NOT NULL,
    [NoOfUnits]                    DECIMAL (18, 10) NOT NULL,
    [Price]                        DECIMAL (18, 10) NOT NULL,
    CONSTRAINT [PK_InvestorSimulatedPortfolios] PRIMARY KEY CLUSTERED ([InvestorSimulatedPortfolioID] ASC),
    CONSTRAINT [FK_InvestorSimulatedPortfolios_Instruments] FOREIGN KEY ([InstrumentID]) REFERENCES [dbo].[Instruments] ([InstrumentID]),
    CONSTRAINT [FK_InvestorSimulatedPortfolios_Investors] FOREIGN KEY ([InvestorID]) REFERENCES [dbo].[Investors] ([InvestorID])
);

