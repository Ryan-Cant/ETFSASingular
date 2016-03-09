CREATE PROCEDURE [InsProcs].[insServerProgramProgress]
(
	@ServerProgramProgressID Int OUTPUT,
	@ServerProgramTypeID Int,
	@Progress VarChar(512),
	@Version VarChar(10),
	@ProgressTypeID Int
)
As

	INSERT INTO ServerProgramLog (ServerProgramID, [Message], CreatedDate)
	VALUES (@ServerProgramTypeID, @Progress, GetDate())

	SET @ServerProgramProgressID = SCOPE_IDENTITY()