CREATE TABLE [dbo].[MarketPrices] (
    [MarketPriceID] INT              IDENTITY (1, 1) NOT NULL,
    [InstrumentID]  INT              NOT NULL,
    [MarketPrice]   DECIMAL (18, 10) NOT NULL,
    [PriceDateTime] DATETIME         NOT NULL,
    [ClosePriceInd] BIT              CONSTRAINT [DF_MarketPrices_ClosePriceInd] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_MarketPrices] PRIMARY KEY CLUSTERED ([MarketPriceID] ASC),
    CONSTRAINT [FK_MarketPrices_Instruments] FOREIGN KEY ([InstrumentID]) REFERENCES [dbo].[Instruments] ([InstrumentID])
);

