

CREATE PROCEDURE DelProcs.delInvestorDocument
(
  @InvestorDocumentID int
)
AS

DELETE FROM InvestorDocuments WHERE InvestorDocumentID = @InvestorDocumentID


RETURN