

CREATE PROCEDURE InsProcs.insDocumentType
(
  @DocumentTypeID int OUTPUT,
  @DocumentType varchar(50)
)
AS

-- Insert statement
INSERT INTO DocumentTypes
(
  DocumentType
)
VALUES
(
  @DocumentType
)
SET @DocumentTypeID = SCOPE_IDENTITY()


RETURN