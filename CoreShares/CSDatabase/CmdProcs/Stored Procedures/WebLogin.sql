
/*
[CmdProcs].[WebLogin] 0, 'siya', 'p'
[CmdProcs].[WebLogin] 0, 'superu', 'p'
*/
CREATE PROCEDURE [CmdProcs].[WebLogin]
(
	@RefreshingRoles Bit = 0,
	@UserName VarChar(50),
	@Password VarChar(500)
)
AS

--Check if the user name exists, and get the password info.
DECLARE @UserID Int, @Salt Char(16), @UserPassword VarBinary(500), @IsAuthenticated Bit
SELECT @UserID = UserID, @Salt = Salt, @UserPassword = [Password]
FROM Users 
WHERE UserName = @UserName


--Compare the calculated hash with the stored hash.
SET @IsAuthenticated = CASE WHEN @RefreshingRoles = 1 OR HASHBYTES ('SHA1', @Password + @Salt) = @UserPassword THEN 1 ELSE 0 END


--If the user is authenticated, return the identity info
IF @UserID IS NOT NULL AND @IsAuthenticated = 1
BEGIN
	INSERT INTO LoginAudits (UserID, CreatedDate, MachineName, WindowsName, LoginType, RefreshedRolesInd)
	VALUES (@UserID, GetDate(), '', '', 1, @RefreshingRoles)

	SELECT	u.UserID, 
					UserName, 
					u.FirstName + ' ' + LastName As FullName, 
					CONVERT(Bit, CASE WHEN u.UserID = 1 THEN 1 ELSE 0 END) As Administrator,
					PasswordChangeDate, 
					u.EmailAddress,
					FirstTimeLogin,
					ISNULL(i.InvestorID,0) AS InvestorID
	FROM Users u
	LEFT JOIN Investors i ON i.UserID = u.UserID
	WHERE u.UserID = @UserID


		SELECT sr.SectionName, sr.SecurityRole
	FROM SecurityRoles sr
	INNER JOIN SecurityGroupRoles sgr ON sr.SecurityRoleID = sgr.SecurityRoleID
	INNER JOIN SecurityGroupUsers sgu ON sgu.SecurityGroupID = sgr.SecurityGroupID
	INNER JOIN Users u ON sgu.UserID = u.UserID
	WHERE u.UserID = @UserID

	--SELECT sgr.SecurityRoleID
	--FROM SecurityGroupRoles sgr 
	--INNER JOIN SecurityGroupUsers sgu ON sgu.SecurityGroupID = sgr.SecurityGroupID
	--INNER JOIN Users u ON sgu.UserID = u.UserID
	--WHERE u.UserID = @UserID

END





RETURN