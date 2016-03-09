CREATE TABLE [dbo].[Instruments] (
    [InstrumentID]   INT          IDENTITY (1, 1) NOT NULL,
    [InstrumentCode] VARCHAR (10) NOT NULL,
    [Instrument]     VARCHAR (50) NOT NULL,
    [MoneyMarketInd] BIT          CONSTRAINT [DF_Instruments_MoneyMarket] DEFAULT ((0)) NOT NULL,
    [OldInd]         BIT          CONSTRAINT [DF_Instruments_OldInd] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Instruments] PRIMARY KEY CLUSTERED ([InstrumentID] ASC),
    CONSTRAINT [CK_Instruments_Instrument_Required] CHECK (len([Instrument])>(0)),
    CONSTRAINT [CK_Instruments_InstrumentCode_Required] CHECK (len([InstrumentCode])>(0))
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Instruments_Instrument_Unique]
    ON [dbo].[Instruments]([Instrument] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [NonClusteredIndex-20160204-185324]
    ON [dbo].[Instruments]([MoneyMarketInd] ASC) WHERE ([OldInd]=(0) AND [MoneyMarketInd]=(1));


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Instruments_InstrumentCode_Unique]
    ON [dbo].[Instruments]([InstrumentCode] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Instrument must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'INDEX', @level2name = N'IX_Instruments_Instrument_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Instrument code must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'INDEX', @level2name = N'IX_Instruments_InstrumentCode_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Instrument is Required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'CONSTRAINT', @level2name = N'CK_Instruments_Instrument_Required';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Instrument Code required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'CONSTRAINT', @level2name = N'CK_Instruments_InstrumentCode_Required';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Used to mark instruments that are no longer available.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'COLUMN', @level2name = N'OldInd';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Indicates that this Instrument is a Money market intrument which is the default instument used for holding Cash.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'COLUMN', @level2name = N'MoneyMarketInd';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Instrument name. ', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'COLUMN', @level2name = N'Instrument';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Code used to Uniquely identify an Instrument', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Instruments', @level2type = N'COLUMN', @level2name = N'InstrumentCode';

