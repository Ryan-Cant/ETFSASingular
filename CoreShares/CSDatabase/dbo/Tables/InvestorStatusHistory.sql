CREATE TABLE [dbo].[InvestorStatusHistory] (
    [InvestorStatusHistoryID] INT      IDENTITY (1, 1) NOT NULL,
    [InvestorID]              INT      NOT NULL,
    [InvestorStatusID]        INT      NOT NULL,
    [CreatedDate]             DATETIME NOT NULL,
    CONSTRAINT [PK_InvestorStatusHistory] PRIMARY KEY CLUSTERED ([InvestorStatusHistoryID] ASC),
    CONSTRAINT [FK_InvestorStatusHistory_Investors] FOREIGN KEY ([InvestorID]) REFERENCES [dbo].[Investors] ([InvestorID]),
    CONSTRAINT [FK_InvestorStatusHistory_InvestorStatus] FOREIGN KEY ([InvestorStatusID]) REFERENCES [dbo].[InvestorStatus] ([InvestorStatusID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date and time this history record was created', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorStatusHistory', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'References the status to which the Investor''s registration process has changed to', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorStatusHistory', @level2type = N'COLUMN', @level2name = N'InvestorStatusID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'References the Investor who''s registration status has changed', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorStatusHistory', @level2type = N'COLUMN', @level2name = N'InvestorID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated unique identifier', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorStatusHistory', @level2type = N'COLUMN', @level2name = N'InvestorStatusHistoryID';

