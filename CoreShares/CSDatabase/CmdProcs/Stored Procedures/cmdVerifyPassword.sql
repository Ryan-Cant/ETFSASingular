
/*

	SELECT *
	FROM Users
	
		EXEC [CmdProcs].[cmdVerifyPassword] 1, 'pa'
	
*/
CREATE PROCEDURE [CmdProcs].[cmdVerifyPassword]
(
	@UserID Int,
	@OldPassword VarChar(100)
)
As

DECLARE @IsAuthenticated Bit

	DECLARE @Salt Char(16), @UserPassword VarBinary(500)
	SELECT @Salt = Salt, @UserPassword = [Password]
	FROM Users 
	WHERE UserID = @UserID

	--Compare the calculated hash with the stored hash.
	SET @IsAuthenticated = CASE WHEN HASHBYTES ('SHA1', @OldPassword + @Salt) = @UserPassword THEN 1 ELSE 0 END




SELECT @IsAuthenticated