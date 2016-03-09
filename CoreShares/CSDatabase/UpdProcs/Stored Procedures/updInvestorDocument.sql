

CREATE PROCEDURE [UpdProcs].[updInvestorDocument]
(
  @InvestorDocumentID int,
	@InvestorID int,
  @DocumentID int,
  @DocumentTypeID int
)
AS


-- Update statement
UPDATE InvestorDocuments
SET
  DocumentTypeID = @DocumentTypeID
WHERE InvestorDocumentID = @InvestorDocumentID
	AND InvestorID = @InvestorID


RETURN