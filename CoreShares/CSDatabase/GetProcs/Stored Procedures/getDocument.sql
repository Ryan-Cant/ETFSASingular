/*

EXEC [GetProcs].[getDocument] 4


*/
CREATE PROCEDURE [GetProcs].[getDocument]
(
  @DocumentID int
)
AS

SELECT DocumentID, DocumentName, Document, CreatedBy, CreatedDateTime, ModifiedBy, ModifiedDateTime
FROM Documents 
WHERE DocumentID = @DocumentID


RETURN