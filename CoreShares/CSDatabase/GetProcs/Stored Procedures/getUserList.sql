


CREATE PROCEDURE [GetProcs].[getUserList]
AS

SELECT	u.UserID, u.FirstName, u.LastName, u.UserName, '' As [Password], 
				u.PasswordChangeDate, u.EmailAddress, uCreated.UserName, u.CreatedDate
FROM Users u
INNER JOIN Users uCreated ON u.CreatedBy = uCreated.UserID

SELECT sgu.SecurityGroupUserID, sgu.SecurityGroupID, sgu.UserID
FROM SecurityGroupUsers sgu


RETURN