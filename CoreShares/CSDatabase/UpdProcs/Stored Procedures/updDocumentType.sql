

CREATE PROCEDURE UpdProcs.updDocumentType
(
  @DocumentTypeID int,
  @DocumentType varchar(50)
)
AS

-- Update statement
UPDATE DocumentTypes
SET
  DocumentType = @DocumentType
WHERE DocumentTypeID = @DocumentTypeID


RETURN