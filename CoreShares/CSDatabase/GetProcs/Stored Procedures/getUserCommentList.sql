
CREATE PROCEDURE [GetProcs].[getUserCommentList]
(
 @UserID AS int,
 @CommentDate AS Date
)

AS

SET NOCOUNT ON

SELECT UserCommertID, UserID, CallTypeID, Comment, CommentDate
FROM UserComments
WHERE UserID = @UserID
AND Convert(Date, CommentDate) = @CommentDate


RETURN