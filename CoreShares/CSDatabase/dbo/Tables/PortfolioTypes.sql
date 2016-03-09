CREATE TABLE [dbo].[PortfolioTypes] (
    [PortfolioTypeID] INT          IDENTITY (1, 1) NOT NULL,
    [PortfolioType]   VARCHAR (50) NOT NULL,
    [TaxFree]         BIT          CONSTRAINT [DF_PortfolioTypes_TaxFree] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_PortfolioTypes] PRIMARY KEY CLUSTERED ([PortfolioTypeID] ASC),
    CONSTRAINT [CK_PortfolioTypes_PortfolioType_Required] CHECK (len([PortfolioType])>(0))
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_PortfolioTypes_PortFolioType_Unique]
    ON [dbo].[PortfolioTypes]([PortfolioType] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'PortFolio Type must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PortfolioTypes', @level2type = N'INDEX', @level2name = N'IX_PortfolioTypes_PortFolioType_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Portfolio Type is required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PortfolioTypes', @level2type = N'CONSTRAINT', @level2name = N'CK_PortfolioTypes_PortfolioType_Required';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Indicates that this portfolio type is a tax free savings account.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PortfolioTypes', @level2type = N'COLUMN', @level2name = N'TaxFree';

