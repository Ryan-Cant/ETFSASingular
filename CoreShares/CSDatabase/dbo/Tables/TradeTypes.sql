CREATE TABLE [dbo].[TradeTypes] (
    [TradeTypeID] INT           NOT NULL,
    [TradeType]   VARCHAR (100) CONSTRAINT [DF_TradeTypes_TradeType] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_TradeTypes] PRIMARY KEY CLUSTERED ([TradeTypeID] ASC),
    CONSTRAINT [CK_TradeTypes_TradeType_Required] CHECK (len([TradeType])>(0))
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_TradeTypes_TradeType_Unique]
    ON [dbo].[TradeTypes]([TradeType] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Trade Type must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeTypes', @level2type = N'INDEX', @level2name = N'IX_TradeTypes_TradeType_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Trade type is required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeTypes', @level2type = N'CONSTRAINT', @level2name = N'CK_TradeTypes_TradeType_Required';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeTypes', @level2type = N'CONSTRAINT', @level2name = N'PK_TradeTypes';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Trade type (Instruction Type) for the related trade.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'TradeTypes', @level2type = N'COLUMN', @level2name = N'TradeType';

