/*

[GetProcs].[getPortfolioTypeList]


*/
CREATE PROCEDURE [GetProcs].[getPortfolioTypeList]
AS

SET NOCOUNT ON

SELECT PortfolioTypeID, PortfolioType, TaxFree
FROM PortfolioTypes



RETURN