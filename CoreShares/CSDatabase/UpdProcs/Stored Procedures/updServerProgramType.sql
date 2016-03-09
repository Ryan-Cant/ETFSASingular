

CREATE PROCEDURE [UpdProcs].[updServerProgramType]
(
  @ServerProgramTypeID int,
  @ServerProgramType varchar(50),
  @Info varbinary(MAX),
  @ActiveInd bit
)
AS

-- Update statement
UPDATE ServerPrograms
SET
  ServerProgram = @ServerProgramType,
  Info = @Info,
  ActiveInd = @ActiveInd
WHERE ServerProgramID = @ServerProgramTypeID


RETURN