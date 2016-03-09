
CREATE PROCEDURE [CmdProcs].[cmdInsAPIEvent]
(
	@UserID Int = NULL,
	@RequestUrl VarChar(100),
	@Method VarChar(10),
	@OtherData VarChar(1024) = ''
)
AS

	INSERT INTO APIEvents (UserID, RequestUrl, Method, CreatedDate, OtherData)
	VALUES (@UserID, @RequestUrl, @Method, GETDATE(), @OtherData)
	
	--SELECT SCOPE_IDENTITY()

RETURN