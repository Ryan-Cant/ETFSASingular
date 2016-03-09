/*

EXEC [GetProcs].[getInstrumentList] NULL, 1, 0
EXEC [GetProcs].[getInstrumentList] NULL, 0, 0


*/
CREATE PROCEDURE [GetProcs].[getInstrumentList]
(
	@InstrumentID Int = NULL,
	@MoneyMarketInd Bit = NULL,
	@OldInd Bit = NULL
)
AS

SET NOCOUNT ON

SELECT InstrumentID, InstrumentCode, Instrument, MoneyMarketInd, OldInd
FROM Instruments
WHERE (@InstrumentID IS NULL OR InstrumentID = @InstrumentID)
	AND (@MoneyMarketInd IS NULL OR MoneyMarketInd = @MoneyMarketInd)
	AND (@OldInd IS NULL OR OldInd = @OldInd)



RETURN