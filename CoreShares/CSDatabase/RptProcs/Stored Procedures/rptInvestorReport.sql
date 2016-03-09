
/*
 [RptProcs].[rptInvestorReport] 'FICA Pending'
 select *
 From InvestorStatus
*/

CREATE PROCEDURE [RptProcs].[rptInvestorReport]
(
 @InvestorStatusID Int = NULL
)
AS

SELECT FirstName, Surname,IDNo, BirthDate, iss.InvestorStatus,EmailAddress,CellNo, TaxNumber, AddressLine1, AddressLine2, Suburb, City, p.Province, c.CountryName, PostalCode
FROM Investors i
INNER JOIN InvestorStatus iss ON iss.InvestorStatusID =  i.InvestorStatusID
LEFT JOIN Provinces p ON p.ProvinceID = i.ProvinceID
LEFT JOIN Countries c ON c.CountryID = i.CountryID
WHERE (@InvestorStatusID IS NULL OR i.InvestorStatusID = @InvestorStatusID)