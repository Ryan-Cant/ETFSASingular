

CREATE PROCEDURE [InsProcs].[insUserComment]
(
  @UserCommertID int OUTPUT,
  @UserID int,
  @CallTypeID int,
  @Comment varchar(1500)
  --@CommentDate datetime
)
AS

-- Insert statement
INSERT INTO UserComments
(
  UserID,
  CallTypeID,
  Comment,
  CommentDate
)
VALUES
(
  @UserID,
  @CallTypeID,
  @Comment,
	--@CommentDate
  GetDate()
)
SET @UserCommertID = SCOPE_IDENTITY()


RETURN