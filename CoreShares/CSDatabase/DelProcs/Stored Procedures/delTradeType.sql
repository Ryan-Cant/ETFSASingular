

CREATE PROCEDURE DelProcs.delTradeType
(
  @TradeTypeID int
)
AS

DELETE FROM TradeTypes WHERE TradeTypeID = @TradeTypeID


RETURN