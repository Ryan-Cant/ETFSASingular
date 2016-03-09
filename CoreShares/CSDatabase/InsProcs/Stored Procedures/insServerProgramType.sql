

CREATE PROCEDURE [InsProcs].[insServerProgramType]
(
  @ServerProgramTypeID int OUTPUT,
  @ServerProgramType varchar(50),
  @Info varbinary(MAX),
  @ActiveInd bit
)
AS

-- Insert statement
INSERT INTO ServerPrograms
(
  ServerProgram,
  Info,
  ActiveInd
)
VALUES
(
  @ServerProgramType,
  @Info,
  @ActiveInd
)
SET @ServerProgramTypeID = SCOPE_IDENTITY()


RETURN