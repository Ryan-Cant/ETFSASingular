

CREATE PROCEDURE [UpdProcs].[updUserComment]
(
  @UserCommertID int,
  @UserID int,
  @CallTypeID int,
  @Comment varchar(1500)
  --@CommentDate datetime
)
AS

-- Update statement
UPDATE UserComments
SET
  UserID = @UserID,
  CallTypeID = @CallTypeID,
  Comment = @Comment
  --CommentDate = @CommentDate
WHERE UserCommertID = @UserCommertID


RETURN