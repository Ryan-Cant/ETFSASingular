CREATE PROCEDURE [UpdProcs].[updEmailAttachment]
(
  @EmailAttachmentID int,
  @EmailID int,
  @AttachmentName varchar(255),
  @AddressOfAttachment varchar(512),
  @AttachmentData image
)
AS

-- Update statement
UPDATE EmailAttachments
SET
  EmailID = @EmailID,
  AttachmentName = @AttachmentName,
  AddressOfAttachment = @AddressOfAttachment,
  AttachmentData = @AttachmentData
WHERE EmailAttachmentID = @EmailAttachmentID


RETURN