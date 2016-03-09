
CREATE PROCEDURE [GetProcs].[getBankList]
AS

SET NOCOUNT ON

SELECT BankID, BankName, DefaultBranchCode, ImportDate
FROM Banks



RETURN