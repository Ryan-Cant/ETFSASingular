CREATE PROCEDURE [InsProcs].[insEmail]
(
  @EmailID int OUTPUT,
  @ToEmailAddress varchar(1000),
  @FromEmailAddress varchar(100),
  @FriendlyFrom varchar(50),
  @Subject varchar(255),
  @Body text,
  @CCEmailAddresses varchar(1000),
  @CreatedBy varchar(255),
  @DateToSend datetime,
  @SentDate datetime,
  @NotSentError varchar(1024),
  @Ignore bit
)
AS

DECLARE @CreatedDate DateTime

SET @CreatedDate = GetDate()

-- Insert statement
INSERT INTO Emails
(
  ToEmailAddress,
  FromEmailAddress,
  FriendlyFrom,
  Subject,
  Body,
  CCEmailAddresses,
  CreatedBy,
  CreatedDate,
  DateToSend,
  SentDate,
  NotSentError,
  Ignore
)
VALUES
(
  @ToEmailAddress,
  @FromEmailAddress,
  @FriendlyFrom,
  @Subject,
  @Body,
  @CCEmailAddresses,
  @CreatedBy,
  @CreatedDate,
  @DateToSend,
  @SentDate,
  @NotSentError,
  @Ignore
)
SET @EmailID = SCOPE_IDENTITY()


RETURN