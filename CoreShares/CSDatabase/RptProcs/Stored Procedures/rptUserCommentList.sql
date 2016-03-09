
/* 

exec [RptProcs].[rptUserCommentList] '20160120','20160223'
*/

CREATE PROCEDURE [RptProcs].[rptUserCommentList]
(
 @StartDate AS Date ,
 @EndDate AS Date 
)

AS

SET NOCOUNT ON

SELECT UserCommertID, u.FirstName +' '+ u.LastName As [Operator Name], ct.CallType, Comment, CommentDate
FROM UserComments uc
INNER JOIN Users u ON u.UserID = uc.UserID 
INNER JOIN CallTypes ct ON ct.CallTypeID = uc.CallTypeID
WHERE (Convert(Date, CommentDate) BETWEEN @StartDate AND @EndDate)