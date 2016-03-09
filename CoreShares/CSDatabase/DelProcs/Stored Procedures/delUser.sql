CREATE PROCEDURE DelProcs.delUser
(
	@UserID Int
)
As

DELETE FROM Users WHERE UserID = @UserID