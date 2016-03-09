
CREATE PROCEDURE GetProcs.getDocumentTypeList
AS

SET NOCOUNT ON

SELECT DocumentTypeID, DocumentType
FROM DocumentTypes



RETURN