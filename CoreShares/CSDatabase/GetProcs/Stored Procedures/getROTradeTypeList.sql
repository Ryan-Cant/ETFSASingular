
CREATE PROCEDURE GetProcs.getROTradeTypeList
AS

SET NOCOUNT ON

SELECT TradeTypeID, TradeType
FROM TradeTypes



RETURN