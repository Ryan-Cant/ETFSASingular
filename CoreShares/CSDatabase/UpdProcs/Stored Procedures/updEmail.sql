CREATE PROCEDURE [UpdProcs].[updEmail]
(
  @EmailID int,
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

-- Update statement
UPDATE Emails
SET
  ToEmailAddress = @ToEmailAddress,
  FromEmailAddress = @FromEmailAddress,
  FriendlyFrom = @FriendlyFrom,
  Subject = @Subject,
  Body = @Body,
  CCEmailAddresses = @CCEmailAddresses,
  DateToSend = @DateToSend,
  SentDate = @SentDate,
  NotSentError = @NotSentError,
  Ignore = @Ignore
WHERE EmailID = @EmailID


RETURN