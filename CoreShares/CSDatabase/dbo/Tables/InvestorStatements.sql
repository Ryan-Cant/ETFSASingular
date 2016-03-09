CREATE TABLE [dbo].[InvestorStatements] (
    [InvestorStatementID] INT              IDENTITY (1, 1) NOT NULL,
    [InvestorID]          INT              NOT NULL,
    [InstrumentID]        INT              NOT NULL,
    [StartDate]           DATE             NOT NULL,
    [EndDate]             DATE             NOT NULL,
    [NoOfUnits]           DECIMAL (18, 10) NOT NULL,
    [Amount]              DECIMAL (18, 10) NOT NULL,
    CONSTRAINT [PK_InvestorStatements] PRIMARY KEY CLUSTERED ([InvestorStatementID] ASC),
    CONSTRAINT [FK_InvestorStatements_Instruments] FOREIGN KEY ([InstrumentID]) REFERENCES [dbo].[Instruments] ([InstrumentID]),
    CONSTRAINT [FK_InvestorStatements_Investors] FOREIGN KEY ([InvestorID]) REFERENCES [dbo].[Investors] ([InvestorID])
);

