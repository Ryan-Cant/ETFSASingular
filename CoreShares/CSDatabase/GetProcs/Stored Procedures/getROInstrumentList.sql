
CREATE PROCEDURE GetProcs.getROInstrumentList
AS

SET NOCOUNT ON

SELECT InstrumentID, InstrumentCode, Instrument, MoneyMarketInd, OldInd
FROM Instruments



RETURN