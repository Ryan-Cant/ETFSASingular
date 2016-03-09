

CREATE PROCEDURE [UpdProcs].[updInstrument]
(
  @InstrumentID int,
  @InstrumentCode varchar(10),
  @Instrument varchar(50),
	@MoneyMarketInd Bit,
  @OldInd bit
)
AS

-- Update statement
UPDATE Instruments
SET
  InstrumentCode = @InstrumentCode,
  Instrument = @Instrument,
	MoneyMarketInd = @MoneyMarketInd,
  OldInd = @OldInd
WHERE InstrumentID = @InstrumentID


RETURN