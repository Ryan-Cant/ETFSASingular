
CREATE PROCEDURE [GetProcs].[getDocumentList] 
(
	@DocumentID int
)
AS

SET NOCOUNT ON

SELECT DocumentID, DocumentName, Document
FROM Documents
WHERE @DocumentID = DocumentID



RETURN