

CREATE PROCEDURE InsProcs.insCallType
(
  @CallTypeID int OUTPUT,
  @CallType varchar(100)
)
AS

-- Insert statement
INSERT INTO CallTypes
(
  CallType
)
VALUES
(
  @CallType
)
SET @CallTypeID = SCOPE_IDENTITY()


RETURN