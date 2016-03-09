CREATE TABLE [dbo].[Portfolios] (
    [PortfolioID]       INT              IDENTITY (1, 1) NOT NULL,
    [RecordUID]         UNIQUEIDENTIFIER NOT NULL,
    [InvestorID]        INT              NOT NULL,
    [PortfolioTypeID]   INT              NOT NULL,
    [PrimaryInd]        BIT              NOT NULL,
    [TermsAcceptedDate] DATETIME         NULL,
    CONSTRAINT [PK_Portfolios] PRIMARY KEY CLUSTERED ([PortfolioID] ASC),
    CONSTRAINT [FK_Portfolios_Investors] FOREIGN KEY ([InvestorID]) REFERENCES [dbo].[Investors] ([InvestorID]),
    CONSTRAINT [FK_Portfolios_PortfolioTypes] FOREIGN KEY ([PortfolioTypeID]) REFERENCES [dbo].[PortfolioTypes] ([PortfolioTypeID])
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Portfolios_RecordUID]
    ON [dbo].[Portfolios]([RecordUID] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Portfolios_UniquePrimaryPortfolio]
    ON [dbo].[Portfolios]([InvestorID] ASC, [PrimaryInd] ASC) WHERE ([PrimaryInd]=(1));


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Portfolios_Unique]
    ON [dbo].[Portfolios]([PortfolioTypeID] ASC, [InvestorID] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and Time the user accepted the terms and conditions for the portfolio.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Portfolios', @level2type = N'COLUMN', @level2name = N'TermsAcceptedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'GUID to unquely identify records with the font end application', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Portfolios', @level2type = N'COLUMN', @level2name = N'RecordUID';

