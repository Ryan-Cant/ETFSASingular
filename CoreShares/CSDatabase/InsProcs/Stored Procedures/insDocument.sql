
CREATE PROCEDURE [InsProcs].[insDocument]
(
	@DocumentID Int OUTPUT,
	@DocumentName VarChar(255) = NULL,
  @Document VarBinary(Max) = NULL,
  @DocumentHash Binary(32) = NULL,
	@ModifiedBy int = NULL
)
As

DECLARE @CreatedBy int, @ModifiedDate DateTime, @CreatedDate DateTime

SET @CreatedBy = @ModifiedBy
SET @ModifiedDate = GetDate()
SET @CreatedDate = @ModifiedDate


SELECT @DocumentID = DocumentID
FROM Documents 
WHERE DocumentHash = @DocumentHash

IF @DocumentID IS NULL
BEGIN

	INSERT INTO Documents (DocumentName, Document, DocumentHash, CreatedBy, CreatedDateTime, ModifiedBy, ModifiedDateTime)
	VALUES (@DocumentName, @Document, @DocumentHash, @CreatedBy, GETDATE(), @CreatedBy, GETDATE())

	SET @DocumentID = SCOPE_IDENTITY()

END


	--Delete orphan documents that are more than 4 hours old.
	DELETE FROM d
	FROM Documents d
	LEFT JOIN InvestorDocuments id ON d.DocumentID = id.DocumentID
	WHERE id.DocumentID IS NULL
		AND d.CreatedDateTime < DATEADD(hour, -4, GETDATE())