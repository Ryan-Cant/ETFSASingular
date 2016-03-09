/*

 EXEC [GetProcs].[getInvestorDocumentList] 1


*/



CREATE PROCEDURE [GetProcs].[getInvestorDocumentList]
(
	@InvestorID int,
	@RecordUID uniqueidentifier = NULL
)
AS

SET NOCOUNT ON

IF @RecordUID IS NULL
BEGIN

	SELECT id.InvestorDocumentID, id.RecordUID, id.InvestorID, id.DocumentID, id.DocumentTypeID
	FROM InvestorDocuments id
	INNER JOIN 
		(
			SELECT id.InvestorID, DocumentTypeID, MAX(CreatedDate) AS MaxCreatedDate
			FROM InvestorDocuments id
			WHERE (@InvestorID = InvestorID)
			GROUP BY id.InvestorID, DocumentTypeID
		) mid on mid.InvestorID = id.InvestorID AND mid.DocumentTypeID = id.DocumentTypeID 
			AND mid.MaxCreatedDate = id.CreatedDate

END
ELSE
BEGIN 

	SELECT InvestorDocumentID, id.RecordUID, id.InvestorID, DocumentID, DocumentTypeID
	FROM InvestorDocuments id
	--INNER JOIN Investors i ON i.InvestorID = id.InvestorID
	WHERE @InvestorID = InvestorID
		AND (@RecordUID = id.RecordUID)

END




RETURN