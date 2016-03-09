CREATE PROCEDURE [DelProcs].[delEmail]
(
  @EmailID int
)
AS

DELETE FROM Emails WHERE EmailID = @EmailID


RETURN