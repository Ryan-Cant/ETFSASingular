

CREATE PROCEDURE DelProcs.delDocumentType
(
  @DocumentTypeID int
)
AS

DELETE FROM DocumentTypes WHERE DocumentTypeID = @DocumentTypeID


RETURN