
/*
	*** WARNING ***
	Access to this stored procedure should be restricted.
	Alternatively, the @CheckOldPassword parameter should be removed, 
	and the old password or an administrator user id and password must 
	be passed into updUser, which gets passed to this proc.
*/
CREATE PROCEDURE CmdProcs.cmdChangePassword
(
	@UserID Int,
	@OldPassword VarChar(100),
	@NewPassword VarChar(100),
	@CheckOldPassword Bit = 1
)
As

DECLARE @IsAuthenticated Bit

IF @CheckOldPassword = 1
BEGIN

	DECLARE @Salt Char(16), @UserPassword VarBinary(500)
	SELECT @Salt = Salt, @UserPassword = [Password]
	FROM Users 
	WHERE UserID = @UserID

	--Compare the calculated hash with the stored hash.
	SET @IsAuthenticated = CASE WHEN HASHBYTES ('SHA1', @OldPassword + @Salt) = @UserPassword THEN 1 ELSE 0 END
	
END
ELSE
BEGIN

	SET @IsAuthenticated = 1

END

IF @IsAuthenticated = 1
BEGIN
	--Generate a new salt, and hash the new password.
	DECLARE @NewSalt Binary(16) = CONVERT(Binary(16), NEWID())

	UPDATE Users
		SET Salt = @NewSalt,
				[Password] = HASHBYTES ('SHA1', @NewPassword + CONVERT(Char(16), @NewSalt)),
				PasswordChangeDate = GETDATE()
	WHERE UserID = @UserID

END

SELECT @IsAuthenticated