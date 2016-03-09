/*

 EXEC [GetProcs].[getInvestorList] 97


*/
CREATE PROCEDURE [GetProcs].[getInvestorList]
(
	@InvestorID Int
)
AS

SET NOCOUNT ON

----DECLARE @InvestorID int = 0
--IF ISNULL(@InvestorID,0) = 0
--BEGIN
--	SET @InvestorID = Fn.GetInvestorID(@UserID) -- ISNULL((SELECT InvestorID FROM Investors WHERE @UserID = UserID),0)
--END

SELECT i.InvestorID, RecordUID, UserID, FirstName, Surname, EmailAddress, 
	i.OTPMethod, i.CellNo, i.IDNo, BirthDate, i.InvestorTypeID, TaxNumber, 
	CountryID, ProvinceID, AddressLine1, AddressLine2, City, Suburb, PostalCode, 
	FicaSubmittedDate, FicaFailedReason, i.FicaVerified, i.ReadyToInvest, i.InvestorStatusID,
	i.tim_id
FROM Investors i
-- No longer using function for this get, but still required when setting the status
--INNER JOIN [Fn].[GetInvestorStatus](@InvestorID) gis ON gis.InvestorID = i.InvestorID
WHERE @InvestorID = i.InvestorID


EXEC GetProcs.getInvestorBankDetailList @InvestorID, @OldInd = 0


RETURN