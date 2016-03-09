

CREATE PROCEDURE [InsProcs].[insInstrument]
(
  @InstrumentID int OUTPUT,
  @InstrumentCode varchar(10),
  @Instrument varchar(50),
	@MoneyMarketInd Bit,
  @OldInd bit
)
AS

-- Insert statement
INSERT INTO Instruments
(
  InstrumentCode,
  Instrument,
	MoneyMarketInd,
  OldInd
)
VALUES
(
  @InstrumentCode,
  @Instrument,
	@MoneyMarketInd,
  @OldInd
)
SET @InstrumentID = SCOPE_IDENTITY()


RETURN