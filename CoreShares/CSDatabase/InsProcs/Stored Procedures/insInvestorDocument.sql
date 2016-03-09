

CREATE PROCEDURE [InsProcs].[insInvestorDocument]
(
  @InvestorDocumentID int OUTPUT,
	@InvestorID int,
	@RecordUID uniqueidentifier,
  @DocumentID int,
  @DocumentTypeID int
)
AS


IF ISNULL(@InvestorID,0) <> 0
BEGIN
	-- Insert statement
	INSERT INTO InvestorDocuments
	(
		RecordUID,
		InvestorID,
		DocumentID,
		DocumentTypeID
	)
	VALUES
	(
		@RecordUID,
		@InvestorID,
		@DocumentID,
		@DocumentTypeID
	)
	SET @InvestorDocumentID = SCOPE_IDENTITY()
END
ELSE
BEGIN
		RAISERROR('CustomError: No Investor linked to this user.', 11,10) WITH NOWAIT
		RETURN
END

RETURN