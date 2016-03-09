

CREATE PROCEDURE DelProcs.delInstrument
(
  @InstrumentID int
)
AS

DELETE FROM Instruments WHERE InstrumentID = @InstrumentID


RETURN