
CREATE PROCEDURE GetProcs.getInvestorTypeList
AS

SET NOCOUNT ON

SELECT InvestorTypeID, InvestorType
FROM InvestorTypes



RETURN