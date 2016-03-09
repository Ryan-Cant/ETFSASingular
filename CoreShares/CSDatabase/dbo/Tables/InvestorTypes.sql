CREATE TABLE [dbo].[InvestorTypes] (
    [InvestorTypeID] INT          IDENTITY (1, 1) NOT NULL,
    [InvestorType]   VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_InvestorTypes] PRIMARY KEY CLUSTERED ([InvestorTypeID] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_InvestorTypes_InvestorType_Unique]
    ON [dbo].[InvestorTypes]([InvestorType] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Investor Type must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorTypes', @level2type = N'INDEX', @level2name = N'IX_InvestorTypes_InvestorType_Unique';

