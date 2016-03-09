CREATE PROCEDURE [DelProcs].[delEmailAttachment]
(
  @EmailAttachmentID int
)
AS

DELETE FROM EmailAttachments WHERE EmailAttachmentID = @EmailAttachmentID


RETURN