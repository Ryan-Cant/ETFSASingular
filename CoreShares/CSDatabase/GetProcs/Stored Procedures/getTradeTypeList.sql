
CREATE PROCEDURE [GetProcs].[getTradeTypeList]
AS

SET NOCOUNT ON

SELECT TradeTypeID, TradeType --, SaleInd
FROM TradeTypes



RETURN