

CREATE PROCEDURE UpdProcs.updCallType
(
  @CallTypeID int,
  @CallType varchar(100)
)
AS

-- Update statement
UPDATE CallTypes
SET
  CallType = @CallType
WHERE CallTypeID = @CallTypeID


RETURN