
CREATE PROCEDURE [GetProcs].[getBankAccountTypeList]
(
	@BankAccountTypeID as Int = null
)
AS

SET NOCOUNT ON

SELECT BankAccountTypeID, BankAccountType
FROM BankAccountTypes
WHERE (@BankAccountTypeID IS NULL OR @BankAccountTypeID = BankAccountTypeID)



RETURN