
CREATE PROCEDURE GetProcs.getROInvestorStatusList
AS

SET NOCOUNT ON

SELECT InvestorStatusID, InvestorStatus
FROM InvestorStatus



RETURN