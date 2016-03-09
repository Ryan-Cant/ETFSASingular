
CREATE PROCEDURE [CmdProcs].[cmdClearOldProgramLogs]

AS

DELETE
-- SELECT *
FROM ServerProgramLog
WHERE CreatedDate < DATEADD(DAY,-5,GetDate())

RETURN