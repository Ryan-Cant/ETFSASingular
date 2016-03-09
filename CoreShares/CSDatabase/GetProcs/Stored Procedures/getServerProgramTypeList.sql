

CREATE PROCEDURE [GetProcs].[getServerProgramTypeList]
(
	@ServiceProgramTypeID Int = NULL
)
AS

SELECT ServerProgramID, ServerProgram, Info, ActiveInd
FROM ServerPrograms
WHERE ServerProgramID = @ServiceProgramTypeID OR @ServiceProgramTypeID IS NULL



RETURN