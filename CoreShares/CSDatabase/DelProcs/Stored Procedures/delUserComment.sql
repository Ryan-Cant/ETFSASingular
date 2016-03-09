

CREATE PROCEDURE DelProcs.delUserComment
(
  @UserCommertID int
)
AS

DELETE FROM UserComments WHERE UserCommertID = @UserCommertID


RETURN