CREATE PROCEDURE [InsProcs].[insEmailAttachment]
(
  @EmailAttachmentID int OUTPUT,
  @EmailID int,
  @AttachmentName varchar(255),
  @AddressOfAttachment varchar(512),
  @AttachmentData image
)
AS

-- Insert statement
INSERT INTO EmailAttachments
(
  EmailID,
  AttachmentName,
  AddressOfAttachment,
  AttachmentData
)
VALUES
(
  @EmailID,
  @AttachmentName,
  @AddressOfAttachment,
  @AttachmentData
)
SET @EmailAttachmentID = SCOPE_IDENTITY()


RETURN