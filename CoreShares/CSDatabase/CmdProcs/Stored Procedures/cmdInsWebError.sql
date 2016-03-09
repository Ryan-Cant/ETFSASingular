
CREATE PROCEDURE [CmdProcs].[cmdInsWebError]
(
	@UserID Int = NULL,
	@Page VarChar(100),
	@Browser VarChar(100),
	@StackTrace VarChar(1024),
	@Error VarChar(1024),
	@OtherData VarChar(1024) = ''
)
AS

	INSERT INTO WebErrors (UserID, Page, Browser, StackTrace, Error, CreatedDate, OtherData)
	VALUES (@UserID, @Page, @Browser, @StackTrace, @Error, GETDATE(), @OtherData)
	
	SELECT SCOPE_IDENTITY()

RETURN